using System;
using Godot;

namespace hakoniwa.drone
{
	/// <summary>
	/// GLB の中のジンバル回転ノード（例: gimbal_pitch）を X 軸まわりに傾ける。
	///
	/// pitchDeg は 0 = 前、+ = 上向き、- = 下向き（機首 -Z の機体で）。
	/// 範囲は GLB の extras（pitch_min_deg / pitch_max_deg）を使い、無ければ Export の値を使う。
	///
	/// 引数（`--` の後ろ）:
	///   --gimbal-pitch=-45  … 角度を指定する
	///   --gimbal-test       … 範囲の両端・範囲外・符号を確かめて終了する（--headless 可）
	/// </summary>
	public partial class GimbalPitch : Node3D
	{
		[Export]
		public NodePath searchRoot;
		[Export]
		public string pivotNodeName = "gimbal_pitch";
		/// <summary>傾きを確かめるときに位置を見る部品（レンズ）。</summary>
		[Export]
		public string lensNodeName = "camera_main_lens";
		[Export]
		public float pitchDeg = 0.0f;
		[Export]
		public float minDeg = -90.0f;
		[Export]
		public float maxDeg = 30.0f;

		private Node3D pivot;
		private Basis restBasis;

		public override void _Ready()
		{
			var root = GetNodeOrNull(searchRoot);
			pivot = root?.FindChild(pivotNodeName, true, false) as Node3D;
			bool test = false;
			foreach (var arg in OS.GetCmdlineUserArgs())
			{
				if (arg == "--gimbal-test") test = true;
				else if (arg.StartsWith("--gimbal-pitch="))
				{
					pitchDeg = float.Parse(arg.Substring("--gimbal-pitch=".Length),
						System.Globalization.CultureInfo.InvariantCulture);
				}
			}
			if (pivot == null)
			{
				GD.PushError($"GimbalPitch: node not found: {pivotNodeName}");
				if (test) GetTree().Quit(1);
				return;
			}
			restBasis = pivot.Basis;
			bool fromModel = ReadRangeFromModel();
			GD.Print($"GimbalPitch: {pivot.Name} range={minDeg}..{maxDeg} deg ({(fromModel ? "GLB extras" : "export")})");
			SetPitch(pitchDeg);
			if (test) RunTest(root, fromModel);
		}

		/// <summary>範囲内に収めて傾ける。実際に設定した角度を返す。</summary>
		public float SetPitch(float deg)
		{
			pitchDeg = Mathf.Clamp(deg, minDeg, maxDeg);
			if (pivot != null)
			{
				pivot.Basis = restBasis * new Basis(Vector3.Right, Mathf.DegToRad(pitchDeg));
			}
			return pitchDeg;
		}

		private bool ReadRangeFromModel()
		{
			if (!pivot.HasMeta("extras")) return false;
			var extras = pivot.GetMeta("extras").AsGodotDictionary();
			if (!extras.ContainsKey("pitch_min_deg") || !extras.ContainsKey("pitch_max_deg")) return false;
			minDeg = extras["pitch_min_deg"].AsSingle();
			maxDeg = extras["pitch_max_deg"].AsSingle();
			return true;
		}

		private void RunTest(Node root, bool fromModel)
		{
			int ok = 0, total = 0;
			void Check(string name, bool pass)
			{
				total++;
				if (pass) ok++;
				GD.Print($"  {name}: {(pass ? "OK" : "NG")}");
			}
			Check("range from GLB", fromModel);
			var lens = root.FindChild(lensNodeName, true, false) as MeshInstance3D;
			Check("lens is under the pivot", lens != null && pivot.IsAncestorOf(lens));
			if (lens != null)
			{
				foreach (float deg in new[] { 0.0f, maxDeg, minDeg })
				{
					SetPitch(deg);
					Vector3 d = (lens.GlobalTransform * lens.GetAabb().GetCenter() - pivot.GlobalPosition).Normalized();
					float actual = Mathf.RadToDeg(Mathf.Atan2(d.Y, -d.Z));
					Check($"pitch {deg,5:F0} -> lens elevation {actual,6:F1}", Math.Abs(actual - deg) < 0.5f);
				}
			}
			Check("clamp above", Mathf.IsEqualApprox(SetPitch(maxDeg + 40.0f), maxDeg));
			Check("clamp below", Mathf.IsEqualApprox(SetPitch(minDeg - 40.0f), minDeg));
			GD.Print($"GIMBALTEST: {ok}/{total} OK");
			GetTree().Quit(ok == total ? 0 : 1);
		}
	}
}
