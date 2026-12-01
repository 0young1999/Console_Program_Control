using System.Threading.Channels;

namespace Console_Program_Control.Service
{
	// 게이트웨이를 기다리게 하지 않고 이벤트를 순서대로 처리한다.
	internal sealed class csDiscordEventQueue
	{
		private readonly Channel<Func<Task>> events = Channel.CreateUnbounded<Func<Task>>(
			new UnboundedChannelOptions { SingleReader = true });
		private readonly Action<Exception> onError;

		internal csDiscordEventQueue(Action<Exception> onError)
		{
			this.onError = onError;
			_ = Task.Run(async () =>
			{
				await foreach (var handler in events.Reader.ReadAllAsync())
				{
					await ExecuteAsync(handler);
				}
			});
		}

		// 응답 제한 시간이 있는 명령은 다른 이벤트의 처리를 기다리지 않는다.
		internal Task RunIndependently(Func<Task> handler)
		{
			_ = Task.Run(() => ExecuteAsync(handler));
			return Task.CompletedTask;
		}

		private async Task ExecuteAsync(Func<Task> handler)
		{
			try { await handler(); }
			catch (Exception ex) { onError(ex); }
		}

		internal Task Enqueue(Func<Task> handler)
		{
			events.Writer.TryWrite(handler);
			return Task.CompletedTask;
		}
	}
}
