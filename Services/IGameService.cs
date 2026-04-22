namespace LabAPI.Services;
using LabAPI.Models;

public interface IGameService
{
    string Guess(int number);
    string Reset();
    Game GetGame();
}
