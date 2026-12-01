using Discord.Interactions;
using Discord.WebSocket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Console_Program_Control.Service
{
	public class csInteractionHandler
	{
		private readonly DiscordSocketClient _client;
		private readonly InteractionService _interactionService;
		private readonly IServiceProvider _services;

		public csInteractionHandler(DiscordSocketClient client, InteractionService interactionService, IServiceProvider services)
		{
			_client = client;
			_interactionService = interactionService;
			_services = services;
		}

		public async Task InitializeAsync()
		{
			_client.Ready += () => csDiscord.Events.RunIndependently(OnReadyAsync);
			_client.InteractionCreated += interaction => csDiscord.IsCustomInteraction(interaction)
				? Task.CompletedTask
				: csDiscord.Events.RunIndependently(() => HandleInteractionAsync(interaction));

			await _interactionService.AddModulesAsync(Assembly.GetExecutingAssembly(), _services);
		}

		private async Task OnReadyAsync()
		{
			WriteLog("슬래시 명령어 등록 시작");
			await _interactionService.RegisterCommandsGloballyAsync(); // 전역 명령어 등록
			WriteLog("슬래시 명령어 등록 완료");
		}

		private async Task HandleInteractionAsync(SocketInteraction interaction)
		{
			string name = interaction is SocketSlashCommand command ? "/" + command.Data.Name
				: (interaction as SocketMessageComponent)?.Data.CustomId ?? interaction.Type.ToString();
			WriteLog($"명령 수신: {name}");
			var context = new SocketInteractionContext(_client, interaction);

			var result = await _interactionService.ExecuteCommandAsync(context, _services);
			if (!result.IsSuccess)
			{
				WriteLog($"명령 실패: {name}, {result}\n{(result is ExecuteResult executed ? executed.Exception : null)}");
				if (!interaction.HasResponded)
					await interaction.RespondAsync("명령을 처리하지 못했어. CPC 로그를 확인해 줘.", ephemeral: true);
			}
			else WriteLog($"명령 완료: {name}");
		}

		private static void WriteLog(string message)
		{
			// 파일 기록이 디스코드 응답을 지연시키지 않도록 별도로 처리한다.
			_ = Task.Run(() => FormMain.GetInstance().MainLogAppend(eMainLogType.DiscordAPI, true, message));
		}
	}
}
