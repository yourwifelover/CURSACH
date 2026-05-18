using APIKEY;
using PRTelegramBot.Builders;
using PRTelegramBot.Models.EventsArgs;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var api = new API();
var bot = new PRBotBuilder(api.telegramToken).Build();

bot.Events.OnCommonLog += TelegramBot_OnCommonLog;
bot.Events.OnErrorLog += TelegramBot_OnErrorLog;
await bot.StartAsync();

while (true)
{
}

async Task TelegramBot_OnErrorLog(ErrorLogEventArgs args)
{
    Console.WriteLine(args.Exception.Message);
}

async Task TelegramBot_OnCommonLog(CommonLogEventArgs args)
{
    Console.WriteLine(args.Message);
}

