using APIKEY;
using PRTelegramBot.Builders;
using PRTelegramBot.Models.EventsArgs;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

var api = new API();
var bot = new PRBotBuilder(api.telegramToken).Build();

bot.Events.OnCommonLog += TelegramBot_OnCommonLog;
bot.Events.OnErrorLog += TelegramBot_OnErrorLog;

await bot.StartAsync();

app.Run();


async Task TelegramBot_OnErrorLog(ErrorLogEventArgs args)
{
    Console.WriteLine(args.Exception.Message);
}

async Task TelegramBot_OnCommonLog(CommonLogEventArgs args)
{
    Console.WriteLine(args.Message);
}