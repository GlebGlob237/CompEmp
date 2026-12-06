using CEConsole;
var (ctx, repo, factory) = AppContextInitializer.Initialize();

using (ctx)
using (factory)
{
    var menu = new Menu(ctx, repo);
    menu.Run();
}
