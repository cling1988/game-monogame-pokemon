using Game.Core.Gameplay;

namespace Game.Core.Scenes;

public sealed class BattleScene : IGameScene
{
    private readonly Random _random = new();
    private readonly SpeciesCatalog _speciesCatalog;
    private readonly List<BattleMove> _moves = [];
    private readonly List<BattleMove> _enemyMoves = [];
    private readonly string _playerSpecies;
    private readonly int _playerLevel;
    private int _playerMaxHp;
    private int _enemyMaxHp;
    private int _playerHp;
    private int _enemyHp;
    private int _actionSelection;
    private int _moveSelection;
    private BattleUiMode _uiMode;
    private string _message = "A wild foe appeared!";
    private TimeSpan _messageTimer;
    private TimeSpan _messageDuration;
    private bool _finishAfterMessage;
    private BattleUiMode _modeAfterMessage = BattleUiMode.ActionMenu;
    private bool _upHeld;
    private bool _downHeld;
    private bool _leftHeld;
    private bool _rightHeld;
    private bool _confirmHeld;
    private bool _cancelHeld;
    private WildEncounter? _pendingEncounter;
    private string _enemySpecies = "Wild Foe";
    private int _enemyLevel = 3;

    public const string SceneName = "Battle";
    public string Name => SceneName;
    public BattleRenderState RenderState => new(
        PlayerSpecies: _playerSpecies,
        PlayerLevel: _playerLevel,
        EnemySpecies: _enemySpecies,
        EnemyLevel: _enemyLevel,
        PlayerHp: _playerHp,
        PlayerMaxHp: _playerMaxHp,
        EnemyHp: _enemyHp,
        EnemyMaxHp: _enemyMaxHp,
        UiMode: _uiMode,
        ActionSelection: _actionSelection,
        MoveSelection: _moveSelection,
        Message: _message,
        Moves: _moves
            .Select(move => new BattleMoveRenderState(move.Name, move.Type, move.Power, move.CurrentPp, move.MaxPp))
            .ToArray());
    public event Action? BattleFinished;

    public BattleScene(SpeciesCatalog speciesCatalog, string playerSpecies = "Bulbasaur", int playerLevel = 5)
    {
        _speciesCatalog = speciesCatalog;
        _playerSpecies = playerSpecies;
        _playerLevel = Math.Max(1, playerLevel);
    }

    public void SetEncounter(WildEncounter encounter)
    {
        _pendingEncounter = encounter;
    }

    public void Enter()
    {
        var playerProfile = _speciesCatalog.BuildProfile(_playerSpecies, _playerLevel);
        _playerMaxHp = playerProfile.MaxHp;
        _playerHp = _playerMaxHp;
        _moves.Clear();
        _moves.AddRange(playerProfile.Moves);

        if (_pendingEncounter is { } encounter)
        {
            _enemySpecies = encounter.Species;
            _enemyLevel = encounter.Level;
        }
        else
        {
            _enemySpecies = "Wild Foe";
            _enemyLevel = 3;
        }

        var enemyProfile = _speciesCatalog.BuildProfile(_enemySpecies, _enemyLevel);
        _enemySpecies = enemyProfile.Species;
        _enemyLevel = enemyProfile.Level;
        _enemyMaxHp = enemyProfile.MaxHp;
        _enemyHp = _enemyMaxHp;
        _enemyMoves.Clear();
        _enemyMoves.AddRange(enemyProfile.Moves);

        _actionSelection = 0;
        _moveSelection = 0;
        _uiMode = BattleUiMode.ActionMenu;
        _message = $"WILD {_enemySpecies.ToUpperInvariant()} L{_enemyLevel} appeared";
        _messageTimer = TimeSpan.Zero;
        _messageDuration = TimeSpan.Zero;
        _finishAfterMessage = false;
        _modeAfterMessage = BattleUiMode.ActionMenu;
        _upHeld = false;
        _downHeld = false;
        _leftHeld = false;
        _rightHeld = false;
        _confirmHeld = false;
        _cancelHeld = false;
        _pendingEncounter = null;
    }

    public void Exit()
    {
    }

    public void Update(GameTickContext context)
    {
        if (_uiMode == BattleUiMode.Message)
        {
            _messageTimer += context.Elapsed;
            if (_messageTimer >= _messageDuration)
            {
                if (_finishAfterMessage)
                {
                    BattleFinished?.Invoke();
                    return;
                }

                _uiMode = _modeAfterMessage;
                _message = _uiMode == BattleUiMode.MoveMenu ? "Choose move" : "Choose action";
                _messageTimer = TimeSpan.Zero;
            }
        }

        var upPressed = context.Input.Up && !_upHeld;
        var downPressed = context.Input.Down && !_downHeld;
        var leftPressed = context.Input.Left && !_leftHeld;
        var rightPressed = context.Input.Right && !_rightHeld;
        var confirmPressed = context.Input.Confirm && !_confirmHeld;
        var cancelPressed = context.Input.Cancel && !_cancelHeld;

        _upHeld = context.Input.Up;
        _downHeld = context.Input.Down;
        _leftHeld = context.Input.Left;
        _rightHeld = context.Input.Right;
        _confirmHeld = context.Input.Confirm;
        _cancelHeld = context.Input.Cancel;

        if (_uiMode == BattleUiMode.Message)
        {
            return;
        }

        if (_uiMode == BattleUiMode.ActionMenu)
        {
            HandleActionMenu(upPressed, downPressed, leftPressed, rightPressed, confirmPressed);
            return;
        }

        if (_uiMode == BattleUiMode.MoveMenu)
        {
            HandleMoveMenu(upPressed, downPressed, leftPressed, rightPressed, confirmPressed, cancelPressed);
        }
    }

    private void HandleActionMenu(bool upPressed, bool downPressed, bool leftPressed, bool rightPressed, bool confirmPressed)
    {
        if (upPressed || leftPressed || downPressed || rightPressed)
        {
            _actionSelection = _actionSelection == 0 ? 1 : 0;
        }

        if (!confirmPressed)
        {
            return;
        }

        if (_actionSelection == 0)
        {
            _uiMode = BattleUiMode.MoveMenu;
            _message = "Choose move";
            return;
        }

        StartMessage($"Got away from {_enemySpecies}", TimeSpan.FromMilliseconds(700), true, BattleUiMode.ActionMenu);
    }

    private void HandleMoveMenu(
        bool upPressed,
        bool downPressed,
        bool leftPressed,
        bool rightPressed,
        bool confirmPressed,
        bool cancelPressed)
    {
        if (cancelPressed)
        {
            _uiMode = BattleUiMode.ActionMenu;
            _message = "Choose action";
            return;
        }

        if (upPressed || leftPressed)
        {
            _moveSelection = (_moveSelection + _moves.Count - 1) % _moves.Count;
        }
        else if (downPressed || rightPressed)
        {
            _moveSelection = (_moveSelection + 1) % _moves.Count;
        }

        if (!confirmPressed)
        {
            return;
        }

        var selectedMove = _moves[_moveSelection];
        if (selectedMove.CurrentPp <= 0)
        {
            StartMessage($"NO PP LEFT FOR {selectedMove.Name}", TimeSpan.FromMilliseconds(700), false, BattleUiMode.MoveMenu);
            return;
        }

        var playerDamage = Math.Max(4, selectedMove.Power / 4 + _random.Next(1, 5));
        _moves[_moveSelection] = selectedMove with { CurrentPp = selectedMove.CurrentPp - 1 };
        _enemyHp = Math.Max(0, _enemyHp - playerDamage);

        if (_enemyHp <= 0)
        {
            StartMessage($"{_enemySpecies.ToUpperInvariant()} FAINTED", TimeSpan.FromMilliseconds(900), true, BattleUiMode.ActionMenu);
            return;
        }

        var enemyMove = _enemyMoves.Count > 0
            ? _enemyMoves[_random.Next(_enemyMoves.Count)]
            : new BattleMove("TACKLE", "NORMAL", 40, 35, 35);
        var enemyDamage = Math.Max(3, enemyMove.Power / 6 + _random.Next(1, 5));
        _playerHp = Math.Max(0, _playerHp - enemyDamage);

        if (_playerHp <= 0)
        {
            StartMessage("YOU BLACKED OUT", TimeSpan.FromMilliseconds(900), true, BattleUiMode.ActionMenu);
            return;
        }

        StartMessage($"USED {selectedMove.Name}", TimeSpan.FromMilliseconds(650), false, BattleUiMode.ActionMenu);
    }

    private void StartMessage(string message, TimeSpan duration, bool finishAfterMessage, BattleUiMode modeAfterMessage)
    {
        _message = message;
        _messageDuration = duration;
        _messageTimer = TimeSpan.Zero;
        _finishAfterMessage = finishAfterMessage;
        _modeAfterMessage = modeAfterMessage;
        _uiMode = BattleUiMode.Message;
    }
}