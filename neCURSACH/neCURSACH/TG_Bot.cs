using Memory;
using Model;
using neCURSACH.Services;
using PRTelegramBot.Attributes;
using PRTelegramBot.Extensions;
using PRTelegramBot.Interfaces;
using PRTelegramBot.Models;
using PRTelegramBot.Models.InlineButtons;
using PRTelegramBot.Services.Messages;
using PRTelegramBot.Utils;
using Telegram.Bot.Types.ReplyMarkups;



namespace neCURSACH
{
    [BotHandler]
    public class TG_Bot
    {
        [InlineCommandAttribute]
        enum headers
        {
            Details = 200,
            Favorite = 210,
            NextPage = 220,
            PreviousPage = 230,
            NextMovie = 240,
            PreviousMovie = 250,
            Genre = 260,
            Action = 270,
            Adventure = 280,
            Animation = 290,
            Comedy = 300,
            Crime = 310,
            Documentary = 320,
            Drama = 330,
            Family = 340,
            Fantasy = 350,
            History = 360,
            Horror = 370,   
            Music = 380,
            Mystery = 390,
            Romance = 400,
            ScienceFiction = 410,
            TVMovie = 420,
            Thriller = 430
        }


        public static int page = 1;
        public static int movienumber = 1;
        public static string genre = "";
        public static List<Result> topRatedList = new List<Result>();

        private static MovieTMDB service = new MovieTMDB();
        private static Storage storage = new Storage();



        #region Menu
        [ReplyMenuHandler("")]
        public static async Task Test(IBotContext context)
        {
            var message = "/menu";
            await MessageSender.Send(context, message);

        }

        [ReplyMenuHandler("/menu")]
        public static async Task Menu(IBotContext context)
        {

            var msg = "Menu";
            var menulist = new List<KeyboardButton>();

            menulist.Add(new KeyboardButton("Popular movies"));
            menulist.Add(new KeyboardButton("Random movie"));
            menulist.Add(new KeyboardButton("Top rated movies"));
            menulist.Add(new KeyboardButton("Search by genre"));
            menulist.Add(new KeyboardButton("Search by name"));
            menulist.Add(new KeyboardButton("Favorite"));
            menulist.Add(new KeyboardButton("Delete"));
  

            var menu = MenuGenerator.ReplyKeyboard(2, menulist, true);
            var option = new OptionMessage();
            option.MenuReplyKeyboardMarkup = menu;

            await MessageSender.Send(context, msg, option);

        }


        #endregion


        #region TextAPIButtons


        [ReplyMenuHandler("Popular movies")]
        public static async Task Popular(IBotContext botcontext)
        {
            botcontext.Update.ClearStepUserHandler();
            try 
            { 

                var result = await service.PopularMovies(page);
                var message = result.results.Select(m => $"{m.title} ({m.release_date})").ToList();
                var text = " ";

                foreach (var movie in message)
                {
                    text += movie + "\n";
                }

                var previous = new InlineCallback("Previous Page", headers.PreviousPage);
                var next = new InlineCallback("Next page", headers.NextPage);
                var inlinelist = new List<IInlineContent>();
                inlinelist.Add(previous);
                inlinelist.Add(next);
                var buttons = MenuGenerator.InlineButtons(2, inlinelist);
                var inline = MenuGenerator.InlineKeyboard(buttons);
                var option = new OptionMessage();
                option.MenuInlineKeyboardMarkup = inline;

                await MessageSender.Send(botcontext, text, option);
            }
            catch (Exception ex)
            {
                await MessageSender.Send(botcontext, "An error occurred while fetching popular movies. Please try again later.");
            }


            //await Message.Send(context, msg, option);

        }



        [ReplyMenuHandler("Random movie")]
        public static async Task Random(IBotContext botContext)
        {
            botContext.Update.ClearStepUserHandler();
            try
            {
                var result = await service.RandomMovie();
                var message = $"{result.title} ({result.release_date})";
                await MessageSender.Send(botContext, message);
            }
            catch (Exception ex)
            {
                await MessageSender.Send(botContext, "An error occurred while fetching a random recent movie. Please try again later.");
            }
        }

        [ReplyMenuHandler("Top rated movies")]
        public static async Task TopRated(IBotContext botContext)
        {
            botContext.Update.ClearStepUserHandler();
            try
            {
                var result = await service.TopRated(20);
                var message = result.Select(m => $"{m.title} ({m.release_date})").ToList();
                topRatedList = result;

                var previous = new InlineCallback("Previous movie", headers.PreviousMovie);
                var next = new InlineCallback("Next movie", headers.NextMovie);
                var inlinelist = new List<IInlineContent>();
                inlinelist.Add(previous);
                inlinelist.Add(next);
                var buttons = MenuGenerator.InlineButtons(2, inlinelist);
                var inline = MenuGenerator.InlineKeyboard(buttons);
                var option = new OptionMessage();
                option.MenuInlineKeyboardMarkup = inline;

                await MessageSender.Send(botContext, message[movienumber], option);
            }
            catch (Exception ex)
            {
                await MessageSender.Send(botContext, "An error occurred while fetching top rated movies. Please try again later.");

            }
        }

        [ReplyMenuHandler("Search by genre")]
        public static async Task SearchByGenre(IBotContext botContext)
        {
            botContext.Update.ClearStepUserHandler();
            try
            {
                var message = "Search by genre";

                var Action = new InlineCallback("Action", headers.Action);
                var Adventure = new InlineCallback("Adventure", headers.Adventure);
                var Animation = new InlineCallback("Animation", headers.Animation);
                var Comedy = new InlineCallback("Comedy", headers.Comedy);
                var Crime = new InlineCallback("Crime", headers.Crime);
                var Documentary = new InlineCallback("Documentary", headers.Documentary);
                var Drama = new InlineCallback("Drama", headers.Drama);
                var Family = new InlineCallback("Family", headers.Family);
                var Fantasy = new InlineCallback("Fantasy", headers.Fantasy);
                var History = new InlineCallback("History", headers.History);
                var Horror = new InlineCallback("Horror", headers.Horror);
                var Music = new InlineCallback("Music", headers.Music);
                var Mystery = new InlineCallback("Mystery", headers.Mystery);
                var Romance = new InlineCallback("Romance", headers.Romance);
                var ScienceFiction = new InlineCallback("Science Fiction", headers.ScienceFiction);
                var TVMovie = new InlineCallback("TV Movie", headers.TVMovie);
                var Thriller = new InlineCallback("Thriller", headers.Thriller);

                var inlinelist = new List<IInlineContent>();
                inlinelist.Add(Action);
                inlinelist.Add(Adventure);
                inlinelist.Add(Animation);
                inlinelist.Add(Comedy);
                inlinelist.Add(Crime);
                inlinelist.Add(Documentary);
                inlinelist.Add(Drama);
                inlinelist.Add(Family);
                inlinelist.Add(Fantasy);
                inlinelist.Add(History);
                inlinelist.Add(Horror);
                inlinelist.Add(Music);
                inlinelist.Add(Mystery);
                inlinelist.Add(Romance);
                inlinelist.Add(ScienceFiction);
                inlinelist.Add(TVMovie);
                inlinelist.Add(Thriller);

                var buttons = MenuGenerator.InlineButtons(2, inlinelist);
                var inline = MenuGenerator.InlineKeyboard(buttons);
                var option = new OptionMessage();
                option.MenuInlineKeyboardMarkup = inline;

                await MessageSender.Send(botContext, message, option);
            }
            catch (Exception ex)
            {
                await MessageSender.Send(botContext, "An error occurred while fetching genres. Please try again later.");
            }
        }

        [ReplyMenuHandler("Search by name")]
        public static async Task SearchByName(IBotContext botContext)
        {
            try
            {

                await MessageSender.Send(botContext, "Enter the movie name");
                botContext.Update.RegisterStepHandler(new StepTelegram(SearchByNameStep));
            }
            catch (Exception ex)
            {
                await MessageSender.Send(botContext, "An error occurred while initiating search by name. Please try again later.");
            }
        }
        public static async Task SearchByNameStep(IBotContext botContext)
        {
            botContext.Update.ClearStepUserHandler();
            var query = botContext.Update.Message.Text;
            var result = await service.FindMovie(query);
            if (result != null)
            {
                await MessageSender.Send(botContext, result.ToString());
            }
            else
            {
                await MessageSender.Send(botContext, "Movie not found. Please try again with a different name.");

            }
            botContext.Update.RegisterStepHandler(new StepTelegram(SearchByNameStep));
        }
        [ReplyMenuHandler("Favorite")]
        public static async Task Favorite(IBotContext botContext)
        {
            botContext.Update.ClearStepUserHandler();
            await MessageSender.Send(botContext, "Enter the movie name to add to favorites");
            botContext.Update.RegisterStepHandler(new StepTelegram(AddToFavorite));
        }
        public static async Task AddToFavorite(IBotContext botContext)
        {
            botContext.Update.ClearStepUserHandler();
            var query = botContext.Update.Message.Text;            
            var result = await storage.Save(query);
            await MessageSender.Send(botContext, result);
            botContext.Update.RegisterStepHandler(new StepTelegram(SearchByNameStep));

        }

        [ReplyMenuHandler("Delete")]
        public static async Task Delete(IBotContext botContext)
        {
            botContext.Update.ClearStepUserHandler();
            await MessageSender.Send(botContext, "Enter the movie name to delete from favorites");
            var query = botContext.Update.Message.Text;
            var result = await storage.Delete(query);
            await MessageSender.Send(botContext, result);
            botContext.Update.RegisterStepHandler(new StepTelegram(DeleteStep));

        } 
        public static async Task DeleteStep(IBotContext botContext)
        {
            botContext.Update.ClearStepUserHandler();
            var query = botContext.Update.Message.Text;
            await storage.Delete(query);
            botContext.Update.RegisterStepHandler(new StepTelegram(Delete));
        }

        #endregion


        #region InlineButtons

        private static OptionMessage GetMovieButtons()
            {
            var next = new InlineCallback("Next movie", headers.NextMovie);
            var previous = new InlineCallback("Previous movie", headers.PreviousMovie);
            var inlinelist = new List<IInlineContent>();
            inlinelist.Add(previous);
            inlinelist.Add(next);
            var buttons = MenuGenerator.InlineButtons(2, inlinelist);
            var inline = MenuGenerator.InlineKeyboard(buttons);
            var option = new OptionMessage();
            option.MenuInlineKeyboardMarkup = inline;
            return option;
        }

        [InlineCallbackHandler<headers>(headers.PreviousPage)]
        public static async Task PreviousPage(IBotContext context)
        {
            try
            {

                var next = new InlineCallback("Next page", headers.NextPage);
                var previous = new InlineCallback("Previous Page", headers.PreviousPage);
                var inlinelist = new List<IInlineContent>();
                inlinelist.Add(previous);
                inlinelist.Add(next);
                var buttons = MenuGenerator.InlineButtons(2, inlinelist);
                var inline = MenuGenerator.InlineKeyboard(buttons);
                var option = new OptionMessage();
                option.MenuInlineKeyboardMarkup = inline;



                if (page > 1)
                {
                    page--;
                }
                var result = await service.PopularMovies(page);
                var text = "";
                foreach (var movie in result.results)
                {
                    text += $"{movie.title} ({movie.release_date})\n";
                }
                await MessageSender.Send(context, text, option);
            }
            catch (Exception ex)
            {
                await MessageSender.Send(context, "An error occurred while fetching the previous page. Please try again later.");
            }
        }

        [InlineCallbackHandler<headers>(headers.NextPage)]
        public static async Task NextPage(IBotContext context) 
        {
            try
            {

                var next = new InlineCallback("Next page", headers.NextPage);
                var previous = new InlineCallback("Previous Page", headers.PreviousPage);
                var inlinelist = new List<IInlineContent>();
                inlinelist.Add(previous);
                inlinelist.Add(next);
                var buttons = MenuGenerator.InlineButtons(2, inlinelist);
                var inline = MenuGenerator.InlineKeyboard(buttons);
                var option = new OptionMessage();
                option.MenuInlineKeyboardMarkup = inline;

                page++;
                var result = await service.PopularMovies(page);
                var text = "";
                foreach (var movie in result.results)
                {
                    text += $"{movie.title} ({movie.release_date})\n";
                }

                await MessageSender.Send(context, text, option);
            }
            catch (Exception ex)
            {
                await MessageSender.Send(context, "An error occurred while fetching the next page. Please try again later.");

            }
        }

        [InlineCallbackHandler<headers>(headers.NextMovie)]
        public static async Task NextMovie(IBotContext context) ///////////!!!!!!!!
        {

            try
            {
                var next = new InlineCallback("Next movie", headers.NextMovie);
                var previous = new InlineCallback("Previous movie", headers.PreviousMovie);
                var inlinelist = new List<IInlineContent>();
                inlinelist.Add(previous);
                inlinelist.Add(next);
                var buttons = MenuGenerator.InlineButtons(2, inlinelist);
                var inline = MenuGenerator.InlineKeyboard(buttons);
                var option = new OptionMessage();
                option.MenuInlineKeyboardMarkup = inline;

                movienumber++;
                var result = topRatedList[movienumber];
                var text = "";
                text += $"{result.title} ({result.release_date})\n";

                await MessageSender.Send(context, text, option);
            }
            catch (Exception ex)
            {
                await MessageSender.Send(context, "An error occurred while fetching the next movie. Please try again later.");

            }
        }

        [InlineCallbackHandler<headers>(headers.PreviousMovie)]
        public static async Task PreviousMovie(IBotContext context) ///////////!!!!!!!!
        {
            try
            {
                var next = new InlineCallback("Next movie", headers.NextMovie);
                var previous = new InlineCallback("Previous movie", headers.PreviousMovie);
                var inlinelist = new List<IInlineContent>();
                inlinelist.Add(previous);
                inlinelist.Add(next);
                var buttons = MenuGenerator.InlineButtons(2, inlinelist);
                var inline = MenuGenerator.InlineKeyboard(buttons);
                var option = new OptionMessage();
                option.MenuInlineKeyboardMarkup = inline;



                if (movienumber > 1)
                {
                    movienumber--;
                }
                var result = topRatedList[movienumber];
                var text = "";
                text += $"{result.title} ({result.release_date})\n";
                await MessageSender.Send(context, text, option);
            }
            catch (Exception ex)
            {
                await MessageSender.Send(context, "An error occurred while fetching the previous movie. Please try again later.");
            }
        }

        [InlineCallbackHandler<headers>(headers.Action)]
        private static async Task ShowGenre(IBotContext context, string genre)
        {

            var result = await service.SearchByGenre(genre);
            var text = "";
            foreach (var movie in result)
                text += $"{movie.title} ({movie.release_date})\n";
            await MessageSender.Send(context, text);
        }
        #region Genres      
        [InlineCallbackHandler<headers>(headers.Action)]
        public static async Task Action(IBotContext context) => await ShowGenre(context, "Action");
        [InlineCallbackHandler<headers>(headers.Adventure)]
        public static async Task Adventure(IBotContext context)=> await ShowGenre(context, "Adventure");

        [InlineCallbackHandler<headers>(headers.Animation)]
        public static async Task Animation(IBotContext context) => await ShowGenre(context, "Animation");

        [InlineCallbackHandler<headers>(headers.Comedy)]
        public static async Task Comedy(IBotContext context) => await ShowGenre(context, "Comedy");
         
        [InlineCallbackHandler<headers>(headers.Crime)]
        public static async Task Crime(IBotContext context) => await ShowGenre(context, "Crime");
        
        [InlineCallbackHandler<headers>(headers.Documentary)]
        public static async Task Documentary(IBotContext context)=> await ShowGenre(context, "Documentary");
        
        [InlineCallbackHandler<headers>(headers.Drama)]
        public static async Task Drama(IBotContext context)=> await ShowGenre(context, "Drama");
        
        [InlineCallbackHandler<headers>(headers.Family)]
        public static async Task Family(IBotContext context)=> await ShowGenre(context, "Family");
        
        [InlineCallbackHandler<headers>(headers.Fantasy)]
        public static async Task Fantasy(IBotContext context)=> await ShowGenre(context, "Fantasy");
        
        [InlineCallbackHandler<headers>(headers.History)] 
        public static async Task History(IBotContext context)=> await ShowGenre(context, "History");
        
        [InlineCallbackHandler<headers>(headers.Horror)]
        public static async Task Horror(IBotContext context)=> await ShowGenre(context, "Horror");
        
        [InlineCallbackHandler<headers>(headers.Music)]
        public static async Task Music(IBotContext context)=> await ShowGenre(context, "Music");
        
        [InlineCallbackHandler<headers>(headers.Mystery)]
        public static async Task Mystery(IBotContext context)=> await ShowGenre(context, "Mystery");
        
        [InlineCallbackHandler<headers>(headers.Romance)]
        public static async Task Romance(IBotContext context)=> await ShowGenre(context, "Romance");
        
        [InlineCallbackHandler<headers>(headers.ScienceFiction)]
        public static async Task ScienceFiction(IBotContext context)=> await ShowGenre(context, "Science Fiction");
        
        [InlineCallbackHandler<headers>(headers.TVMovie)]
        public static async Task TVMovie(IBotContext context)=> await ShowGenre(context, "TV Movie");

        [InlineCallbackHandler<headers>(headers.Thriller)]
        public static async Task Thriller(IBotContext context)=> await ShowGenre(context, "Thriller");
        
        #endregion

        #endregion




    }
}
