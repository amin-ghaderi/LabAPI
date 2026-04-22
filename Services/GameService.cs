using LabAPI.Data;
using LabAPI.Models;

namespace LabAPI.Services;

public class GameService : IGameService
{
    private readonly AppDbContext _db;

    public GameService(AppDbContext db)
    {
        _db = db;
    }

    public string Guess(int number)
    {
        var game = _db.Games.First();

        game.GuessCount++;

        if (number == game.TargetNumber)
        {
            _db.SaveChanges();
            return $"You guessed it in {game.GuessCount} attempts";
        }

        _db.SaveChanges();

        if (number < game.TargetNumber)
            return $"Too low - attempts: {game.GuessCount}";

        return $"Too high - attempts: {game.GuessCount}";
    }

    public string Reset()
    {
        var game = _db.Games.First();

        game.TargetNumber = new Random().Next(1, 101);
        game.GuessCount = 0;

        _db.SaveChanges();

        return "Game has been reset!";
    }

    public Game GetGame()
    {
        return _db.Games.First();
    }
}