using System.Diagnostics;
using System.Net.NetworkInformation;
using Young.Setting;

namespace Console_Program_Control.Service
{
	[Serializable]
	public class csBotActive : csAutoSaveLoad
	{
		private static csBotActive instance;
		public static csBotActive GetInstance()
		{
			if (instance == null) instance = new csBotActive();
			return instance;
		}
		private csBotActive()
		{
			Load();

			_t시스템유지관리 = new Thread(_시스템유지관리);
			_t시스템유지관리.IsBackground = true;
			_t시스템유지관리.Name = "봇시스템유지관리";
			_t시스템유지관리.Start();
		}

		#region 설정부
		public string _s네트워크확인주소 { get; set; } = string.Empty;
		public e_재시작_사유 _e재시작사유 { get; set; } = e_재시작_사유.없음;
		public DateTime _dt재시작사유시작시간 { get; set; } = DateTime.MinValue;
		public List<cs_발언위치> _cs발언위치 { get; set; } = new List<cs_발언위치>();
		#endregion

		#region 하위
		[Serializable]
		public class cs_발언위치 : csAutoSaveLoad
		{
			public string _sServerName { get; set; } = string.Empty;
			public string _sChannelName { get; set; } = string.Empty;
			public bool isConnect = false;
		}
		public enum e_재시작_사유
		{
			없음 = 0,
			네트워크_오류 = 1,
		}
		#endregion

		#region 전역 변수
		private Thread? _t시스템유지관리 = null;
		#endregion

		private void _시스템유지관리()
		{
			Thread.Sleep(10000);

			FormMain main = FormMain.GetInstance();
			csDiscord _discord = csDiscord.GetInstance();

			bool isTimeout = true;
			DateTime timeOut = DateTime.Now + new TimeSpan(0, 1, 0);
			while (timeOut > DateTime.Now)
			{
				if (_discord.IsGatewayConnected())
				{
					isTimeout = false;
					break;
				}
				Thread.Sleep(100);
			}
			if (isTimeout)
			{
				main.MainLogAppend(eMainLogType.BotAcitve, false, $"디스코드 서버 연결 타임 아웃!");
			}

			if (_e재시작사유 == e_재시작_사유.없음)
			{
				main.MainLogAppend(eMainLogType.BotAcitve, false, $"재부팅 감지 : 관리자가 재부팅 하였습니다.");
				foreach (cs_발언위치 item in _cs발언위치)
				{
					_discord.SendMessage(item._sServerName, item._sChannelName, $"봇 서버가 재부팅 되었습니다.\n사유 : 관리자가 재부팅 하였습니다.");
				}
			}
			else
			{
				main.MainLogAppend(eMainLogType.BotAcitve, false, $"재부팅 감지 : {_e재시작사유.ToString()}");
				foreach (cs_발언위치 item in _cs발언위치)
				{
					_discord.SendMessage(item._sServerName, item._sChannelName, $"봇 서버가 재부팅 되었습니다.\n사유 : {_e재시작사유}");
				}
				_e재시작사유 = e_재시작_사유.없음;
				Save();
			}

			while (string.IsNullOrEmpty(_s네트워크확인주소) == false)
			{
				Thread.Sleep(1000);

				using Ping ping = new Ping();

				bool isPingOK = false;

				try
				{
					var replay = ping.Send(_s네트워크확인주소, 500);
					if (replay.Status == IPStatus.Success)
					{
						isPingOK = true;
					}
				}
				catch { }

				if (isPingOK == false)
				{
					if (_e재시작사유 == e_재시작_사유.없음)
					{
						_e재시작사유 = e_재시작_사유.네트워크_오류;
						_dt재시작사유시작시간 = DateTime.Now;

						main.MainLogAppend(eMainLogType.BotAcitve, false, $"네트워크 단선 오류 감지!");
					}
					else if (_dt재시작사유시작시간 + new TimeSpan(0, 1, 0) < DateTime.Now)
					{
						main.MainLogAppend(eMainLogType.BotAcitve, false, $"네트워크 단선 오류 타임아웃!");
						main.MainLogAppend(eMainLogType.BotAcitve, false, $"시스템 재부팅");
						Save();
						RebootSystem();
					}
				}
				else if (_e재시작사유 == e_재시작_사유.네트워크_오류)
				{
					_e재시작사유 = e_재시작_사유.없음;
					Save();
					main.MainLogAppend(eMainLogType.BotAcitve, false, $"네트워크 단선 오류 복귀!");
				}
			}
		}

		private void RebootSystem()
		{
			var psi = new ProcessStartInfo
			{
				FileName = "shutdown",
				//Arguments = "/r /t 0 /f /d p:5:20",
				Arguments = "/r /t 0 /f",
				UseShellExecute = false,   // 콘솔 창 없이 실행
				CreateNoWindow = true,
				RedirectStandardError = true,
				RedirectStandardOutput = true,
			};
			try
			{
				using var p = Process.Start(psi);
				var o = p.StandardOutput.ReadToEnd();
				var e = p.StandardError.ReadToEnd();
				p.WaitForExit();

				File.AppendAllText("shutdown_log.txt",
					$"{DateTime.Now} ExitCode={p.ExitCode}\nOUT:\n{o}\nERR:\n{e}\n\n");
			}
			catch (Exception ex)
			{
				File.AppendAllText("shutdown_log.txt", $"{DateTime.Now} EX: {ex}\n\n");
			}
		}
	}
}
