using APIKEY;
using PRTelegramBot.Builders;
using PRTelegramBot.Models.EventsArgs;

Console.OutputEncoding = System.Text.Encoding.UTF8;




//////////////////////////////////////////////////////////////////////////////////////////////
//var builder = WebApplication.CreateBuilder(args);
//// Add services to the container.
//builder.Services.AddControllers();
//// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();
//var app = builder.Build();
//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}
//app.UseHttpsRedirection();
//app.UseAuthorization();
//app.MapControllers();
//app.Run();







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






