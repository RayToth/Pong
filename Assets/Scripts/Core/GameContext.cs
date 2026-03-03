public class GameContext
{
    public GameManager GameManager { get; private set; }
    public UIManager UIManager { get; private set; }
    public Ball Ball { get; private set; }
    public Player PlayerOne { get; private set; }
    public Player PlayerTwo { get; private set; }

    public GameContext(GameManager gm, UIManager ui, Ball ball, Player playerOne, Player playerTwo)
    {
        GameManager = gm;
        UIManager = ui;
        Ball = ball;
        PlayerOne = playerOne;
        PlayerTwo = playerTwo;
    }

    // PlayerOne index is: 1
    // PlayerTwo index is: 2
    public Player GetPlayer(int playerIndex)
    {
        return playerIndex == 1 ? PlayerOne : PlayerTwo;
    }
}
