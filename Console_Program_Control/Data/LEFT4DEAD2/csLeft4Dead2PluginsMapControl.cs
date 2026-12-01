using System.Text;
using Young.Setting;

namespace Console_Program_Control.Data.LEFT4DEAD2
{
	[Serializable]
	public class csLeft4Dead2PluginsMapControl : csAutoSaveLoad
	{
		private static csLeft4Dead2PluginsMapControl? instance;
		public static csLeft4Dead2PluginsMapControl GetInstance()
		{
			if (instance == null) instance = new csLeft4Dead2PluginsMapControl();
			return instance;
		}
		private csLeft4Dead2PluginsMapControl()
		{
			IsNeedBackup = false;
			Load();
		}

		#region 전역 변수
		public bool isFinaleFirstRun = false;
		public int iRetryCount = 0;
		public int iMaxRetryCount { get; set; } = 2;
		public string lastChapterCode { get; set; } = string.Empty;
		public List<Map> maps { get; set; } = new List<Map>();
		public Map? editMap;
		public Chapter? editChapter;
		#endregion

		#region 함수
		public Chapter? GetChapter(string code)
		{
			foreach (Map map in maps)
			{
				foreach (Chapter chapter in map.chapters)
				{
					if (chapter.sChapterCode == code)
					{
						return chapter;
					}
				}
			}

			return null;
		}
		public Chapter? GetNextChapter()
		{
			if (GetChapter(lastChapterCode) != null)
			{
				bool findLastChapter = false;

				for (int roopCount = 0; roopCount < 2; roopCount++)
				{
					foreach (Map map in maps)
					{
						foreach (Chapter chapter in map.chapters)
						{
							if (chapter.sChapterCode == lastChapterCode)
							{
								findLastChapter = true;
							}
							else
							{
								if (map.isSkip == false && chapter.isSkip == false && findLastChapter)
								{
									return chapter;
								}
							}
						}
					}
				}
			}

			return null;
		}
		public bool isFinale(string chapter)
		{
			foreach (Map map in maps)
			{
				if (map.chapters.Count > 0 && map.chapters[map.chapters.Count - 1].sChapterCode == chapter)
				{
					return true;
				}
			}

			return false;
		}
		#endregion

		#region 하위 클래스
		[Serializable]
		public class Map : csAutoSaveLoad
		{
			public bool isSkip { get; set; } = false;
			public string sMapName { get; set; } = string.Empty;

			public List<Chapter> chapters { get; set; } = new List<Chapter>();
		}

		[Serializable]
		public class Chapter : csAutoSaveLoad
		{
			public bool isSkip { get; set; } = false;
			public string sChapterCode { get; set; } = string.Empty;
			public string sChapterName { get; set; } = string.Empty;
		}
		#endregion

		#region 디스코드 봇 컨트롤
		public string dbShowEditMap()
		{
			if (editMap == null) editMap = new Map();
			editChapter = null;

			int mapIndex = -1;

			for (int i = 0; i < maps.Count; i++)
			{
				if (maps[i] == editMap)
				{
					mapIndex = i;
					break;
				}
			}

			if (mapIndex == -1)
			{
				maps.Add(editMap);
				mapIndex = maps.Count - 1;
			}

			StringBuilder sb = new StringBuilder();
			sb.AppendLine($"{mapIndex + 1}번째 맵입니다.");
			sb.AppendLine($"이름 : {editMap.sMapName}");
			if (editMap.isSkip)
			{
				sb.AppendLine($"스킵 : O");
			}
			else
			{
				sb.AppendLine($"스킵 : X");
			}
			sb.AppendLine($"챕터 리스트({editMap.chapters.Count})");
			for (int i = 0; i < editMap.chapters.Count; i++)
			{
				sb.AppendLine($"{i + 1} : {editMap.chapters[i].sChapterName} | {editMap.chapters[i].sChapterCode}");
			}

			return sb.ToString();
		}
		public string dbShowEditChapter()
		{
			if (editMap == null) return "선택된 수정 맵이 없습니다.";
			if (editChapter == null) return "선택된 수정 챕터가 없습니다.";

			int chapterIndex = -1;
			for (int i = 0; i < editMap.chapters.Count; i++)
			{
				//if (editChapter.isDoNotChanged(editMap.chapters[i]))
				if (editChapter == editMap.chapters[i])
				{
					chapterIndex = i;
					break;
				}
			}

			if (chapterIndex == -1)
			{
				editMap.chapters.Add(editChapter);
				chapterIndex = editMap.chapters.Count - 1;
			}

			StringBuilder sb = new StringBuilder();
			sb.AppendLine($"{chapterIndex + 1}번째 챕터입니다.");
			sb.AppendLine($"이름 : {editChapter.sChapterName}");
			sb.AppendLine($"코드 : {editChapter.sChapterCode}");
			if (editChapter.isSkip)
			{
				sb.AppendLine($"스킵 : O");
			}
			else
			{
				sb.AppendLine($"스킵 : X");
			}

			return sb.ToString();
		}
		#endregion
	}
}
