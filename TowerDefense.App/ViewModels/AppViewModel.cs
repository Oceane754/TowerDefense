using System;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using TowerDefense.Core.Interfaces;
using TowerDefense.Core.Loading;

namespace TowerDefense.App.ViewModels;

// Le ViewModel de la fenêtre. Il ne fait qu'une chose : contenir la partie en cours (Game)
// et en créer une neuve quand le joueur veut rejouer.
public partial class AppViewModel : ViewModelBase
{
    // Le même stockage des scores pour toutes les parties.
    private readonly IScoreStore _scoreStore;

    [ObservableProperty]
    public partial MainViewModel Game { get; set; } = null!;

    public AppViewModel()
    {

        string path = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "TowerDefense",
            "highscores.json");

        _scoreStore = new JsonScoreStore(path);
        Game = CreateGame();
    }

    private MainViewModel CreateGame()
    {
        var game = new MainViewModel(_scoreStore);

        // Quand le joueur clique sur "Rejouer", on remplace la partie par une neuve.
        game.RestartRequested += () => Game = CreateGame();

        return game;
    }
}