using UnityEngine;

public class GameEntryGameplayCCh : GameEntryGameplay
{
    private IInput input;
    private GlobalMover globalMover;
    private Spawner spawner;
    private GameStateManager stateManager;
    private SpawnManager spawnManager;
    private ResourceSystem resourceSystem;
    private CheckpointSystem checkpointSystem;
    //private GameSessionManager gameManager;
    private GameSessionManagerCCh gameManager;
    private ProgressObserver progressObserver;

    public static GameSessionDataContainer DataContainer { get; private set; }
    public static GrappableObjectMediator ObjectMediator { get; private set; }
    public static ScoreSystem GameScoreSystem { get; private set; }

    private Player2DActionBase player;
    private GlobalInputPlayerControllerMonoBase globalInputPlayer;
    private TimerStarter timerStarter;
    private GameTimer gameTimer;

    public static LevelData DataLevel;

    public override void Init()
    {
        //base.Init();
        Debug.Log("GameEntryGameplayCCh Init");

        InitializeReferences();
        InitializeLevel();
        InitializeInterface();
        InitializeAudio();
        InitializeProgress();
        SetupGameManager();
        SetupScoreSystem();
        SetupSpawnerAndProgressBar();
        SetupInterfaceEvents();
        SetupHealthContainer();
        SetupSpawnManager();
        SetupGameStateEvents();
        SetupCheckpointSystem();
        SetupPlayer();
        SetupWinLoseCondition();
        SetupBonuses();
        SetupAchiv();
    }

    private void InitializeReferences()
    {
        input = InputFabric.GetOrCreateInpit();

        globalMover = Object.FindObjectOfType<GlobalMover>();
        spawner = Object.FindObjectOfType<Spawner>();

        ObjectMediator = new GrappableObjectMediator();
        GrapCollider.Mediator = ObjectMediator;
        stateManager = new GameStateManager();
        GameScoreSystem = new ScoreSystem();
        spawnManager = new SpawnManager();
        resourceSystem = new ResourceSystem();
        checkpointSystem = new CheckpointSystem();

        globalInputPlayer = Object.FindObjectOfType<GlobalInputPlayerControllerMonoBase>();
        //gameManager = (new GameObject("GameManager")).AddComponent<GameSessionManager>();
        gameManager = (new GameObject("GameManager")).AddComponent<GameSessionManagerCCh>();

        player = Object.FindObjectOfType<Player2DActionBase>();

        DataContainer = Resources.Load<GameSessionDataContainer>("GameSessionDataContainer").Clone();
        if (DataLevel == null)
            DataLevel = Resources.Load<LevelData>($"Levels/{DataContainer.StandartLevelData}");

        timerStarter = (new GameObject()).AddComponent<TimerStarter>();
        if (timerStarter != null && DataContainer.timerDirection != TimerDirection.None)
        {
            timerStarter.Play(DataLevel != null ? DataLevel.Timer : 0, DataContainer.timerDirection);
        }
        gameTimer = timerStarter.Timer;
    }

    private void InitializeProgress()
    {
        ProgressObserverFacroty.Clear();

        switch (DataContainer.progressType)
        {
            case ProgressType.PosFix:
                //progressObserver = ProgressObserverFacroty.CreateAndInit();
                break;
            case ProgressType.DistFix:
                progressObserver = ProgressObserverFacroty.CreateAndInit(DataContainer.distToNextPhase, 0f);
                break;
            default:
                progressObserver = ProgressObserverFacroty.CreateAndInit();
                break;
        }
    }

    private void InitializeInterface()
    {
        InterfaceManager.Init();
        InterfaceManager.BarMediator.ShowForID("Score", 0);
    }

    private void InitializeAudio()
    {
        AudioManager.Init();
        AudioManager.PlayMusic();

        DataContainer.OnChangeSpeedGame += (speed) => AudioManager.SetSpeedMusic(((speed - 1f) * 0.5f) + 1f);
    }

    private void SetupScoreSystem()
    {
        GameScoreSystem.OnScoreChange += (score, point) =>
        {
            InterfaceManager.BarMediator.ShowForID("Score", score);
        };

        GameScoreSystem.OnAddScore += InterfaceManager.CreateScoreFlyingText;
        GameScoreSystem.OnRemoveScore += InterfaceManager.CreateScoreFlyingText;
    }

    private void SetupSpawnerAndProgressBar()
    {
        /*if (spawner == null)
            return;

        spawner.OnInstructionProgress += (id, progress) =>
        {
            InterfaceManager.BarMediator.ShowForID("Progress", progress);
        };*/

        if (DataContainer.progressType != ProgressType.None)
        {
            progressObserver.OnProgressChange += (progress) => SetInterfaceProgress(progress);
            progressObserver.OnProgressEnd += (etap) => gameManager.NextPhase();
        }

        switch (DataContainer.progressType)
        {
            case ProgressType.DistFix:
                player.OnDistChange += (distV2) => (progressObserver as ProgressObserverDistFix).UpdateData(distV2.magnitude);
                break;
            default:
                spawner.OnInstructionProgress += (id, progress) => SetInterfaceProgress(progress);
                break;
        }

        if (progressObserver != null)
        {
            progressObserver.SetProgress(0f);
        }

        void SetInterfaceProgress(float progress)
        {
            InterfaceManager.BarMediator.ShowForID("Progress", progress);
        }

        gameManager.OnPhaseChange += (phase) =>
        {
            InterfaceManager.BarMediator.ShowForID("NowEtap", phase);
            InterfaceManager.BarMediator.ShowForID("NextEtap", phase + 1);

            DataContainer.IncraiseSpeed();


            switch (DataContainer.progressType)
            {
                case ProgressType.DistFix:
                    ProgressObserverFacroty.CreateAndInit(player.GetDist().magnitude + DataContainer.distToNextPhase, player.GetDist().magnitude);
                    break;
                default:
                    break;
            }

            NextPhaseChanger[] phaseChangers = Object.FindObjectsOfType<NextPhaseChanger>();
            foreach (var changer in phaseChangers)
            {
                changer.ChangePhase(phase);
            }

            if (player)
            {
                if (DataContainer.ScoreNextPhase != 0)
                    GameScoreSystem.AddScore(DataContainer.ScoreNextPhase, player.GetTarget().position);
                if (DataContainer.NextPhaseVFX != null)
                    Object.Destroy(Object.Instantiate(DataContainer.NextPhaseVFX, player.GetTarget().position, Quaternion.identity), 10f);
            }
        };
    }


    private void SetupInterfaceEvents()
    {
        InterfaceManager.OnClose += (window) =>
        {
            if (window is PasueWindowUI)
                stateManager.BackState();
        };

        InterfaceManager.OnOpen += (window) =>
        {
            if (window is PasueWindowUI)
                stateManager.SetState(GameState.Pause);
        };

        if(gameTimer != null)
            gameTimer.OnTick += (s) => InterfaceManager.BarMediator.ShowForID("Timer", s);
    }

    private void SetupHealthContainer()
    {
        DataContainer.HealthContainer.OnChangeValue += (life) => InterfaceManager.BarMediator.ShowForID("Life", life);
        DataContainer.HealthContainer.OnChangeValue += (life) => InterfaceManager.BarMediator.SetMaxForID("Life", DataContainer.HealthContainer.ClampRange.y);
        DataContainer.HealthContainer.UpdateValue();
    }

    private void SetupSpawnManager()
    {
        var settings = Resources.Load<SpawnerSettings>("Spawn/SpawnerSettings");
        spawnManager.Init(spawner, settings);

        if(spawner)
            spawnManager.OnChangeSpeed += spawner.SetSpeed;
        spawnManager.OnChangeSpeed += (speed) => DataContainer.SpeedGame = speed;
        if(globalMover)
            spawnManager.OnChangeSpeed += globalMover.SetSpeedCoef;
    }

    private void SetupGameStateEvents()
    {
        SetupWinLose(DataContainer.IsUseLevels, DataContainer.IsUseStars);

        stateManager.OnStateChange += (state) =>
        {
            GamePause.SetPause(state != GameState.Game);
            AudioManager.PassFilterMusic(state != GameState.Game);

            if (state == GameState.Win || state == GameState.Lose)
            {
                player.gameObject.SetActive(false);
                AudioManager.StopMusic();
                if (gameTimer != null)
                    gameTimer.Stop();
            }
        };
    }

    private void SetupWinLose(bool useLevels = false, bool useStars = false)
    {
        int[] sroreForStars;
        int currentScore, bestScore;
        string saveScoreNick;

        stateManager.OnWin += () =>
        {
            SetupWinLoseData(useLevels, useStars, out sroreForStars, out currentScore, out bestScore, out saveScoreNick);
            InterfaceManager.ShowWinWindow(currentScore, bestScore);//, sroreForStars);
            LeaderBoard.SaveScore(saveScoreNick, GameScoreSystem.Score);

            if (useLevels)
                LevelSelectWindow.CompliteLvl();
        };

        stateManager.OnLose += () =>
        {
            SetupWinLoseData(useLevels, useStars, out sroreForStars, out currentScore, out bestScore, out saveScoreNick);
            InterfaceManager.ShowLoseWindow(currentScore, bestScore);//, sroreForStars);
            if (useLevels == false)
                LeaderBoard.SaveScore(saveScoreNick, currentScore);

            if (player)
                player.Dead();
        };

        static void SetupWinLoseData(bool useLevels, bool useStars, out int[] sroreForStars, out int currentScore, out int bestScore, out string saveScoreNick)
        {
            sroreForStars = null;
            if (useStars)
            {
                sroreForStars = new int[3];
                sroreForStars[2] = (DataLevel.ScoreTarget);
                sroreForStars[1] = (int)(DataLevel.ScoreTarget * 0.6f);
                sroreForStars[0] = (int)(DataLevel.ScoreTarget * 0.3f);
            }

            currentScore = GameScoreSystem.Score;
            bestScore = 0;
            saveScoreNick = $"default";
            if (useLevels)
            {
                RecordData recordData = LeaderBoard.GetScore($"score_{LevelSelectWindow.CurrentLvl}");
                bestScore = recordData != null ? recordData.score : 0;
                saveScoreNick = $"score_{LevelSelectWindow.CurrentLvl}";
            }
            else
            {
                bestScore = LeaderBoard.GetBestScore();
            }
        }
    }

    private void SetupCheckpointSystem()
    {
        checkpointSystem.Init();

        GrapObjectHide[] grapObjectHides = GameObject.FindObjectsOfType<GrapObjectHide>();
        foreach (var grapObjectHide in grapObjectHides)
        {
            grapObjectHide.InitCheckpoint(checkpointSystem);
        }
    }

    private void SetupPlayer()
    {
        SetupGlobalPlayer();

        if (player == null)
            return;

        player.Init(input);
        player.OnDamage += (dmgCont) =>
        {
            DataContainer.HealthContainer.RemoveValue(1);
            if (checkpointSystem != null)
                checkpointSystem.Reload();
        };

        checkpointSystem.OnReload += (point) =>
        {
            if (point != null) player.Reload(point.transform);
        };

        DataContainer.OnChangeSpeedGame += (speed) => player.SetSpeedKof(speed);

        player.OnDistChange += (distV2) => InterfaceManager.BarMediator.ShowForID("Dist", distV2.magnitude);
        player.OnTriggerFinal += () => stateManager.SetState(GameState.Win);
    }

    private void SetupGlobalPlayer()
    {
        if (globalInputPlayer == null)
            return;

        globalInputPlayer.Init(input);
    }

    private void SetupWinLoseCondition()
    {
        //if(gameTimer != null)
            //gameTimer.OnComplete += () => stateManager.SetState(GameState.Win);

        DataContainer.HealthContainer.OnDownfullValue += (_) =>
        {
            stateManager.SetState(GameState.Lose);
        };

        TriggerAtPlayer triggerFinal = TriggerAtPlayer.FindWithID("Final");
        if(triggerFinal)
            triggerFinal.OnPlayerEnter += () => stateManager.SetState(GameState.Win);
    }

    private void InitializeLevel()
    {
        if (DataLevel == null)
            return;

        GameObject levelGO = GameObject.Find("Level");
        if (levelGO == null)
            return;

        Transform levelTr = levelGO.transform;
        if(DataLevel.LevelPrefab)
            GameObject.Instantiate(DataLevel.LevelPrefab, levelTr);
    }

    private void SetupBonuses()
    {
        ObjectMediator.Subscribe<AddScoreGrapAction>((beh, grapOb) =>
        {
            GameScoreSystem.AddScore(beh.AddScore);
            if(grapOb != null)
                InterfaceManager.CreateScoreFlyingText(beh.AddScore, grapOb.transform.position, 0.004f);
        });

        ObjectMediator.Subscribe<AddLifeGrapAction>((beh, grapOb) =>
        {
            DataContainer.HealthContainer.AddValue(beh.AddLife);
        });

        ObjectMediator.Subscribe<ClearObstaclesGrapAction>((beh, grapOb) =>
        {
            spawner.ClearRandomObstacles(beh.Procent, "Enemy");
        });

        ObjectMediator.Subscribe<InfinityFlyGrapAction>((beh, grapOb) =>
        {
            player.InfinityFly(beh.Duration);
        });

        ObjectMediator.Subscribe<SlowMotionGrapAction>((beh, grapOb) =>
        {
            player.SlowMotion(beh.Duration);
        });

        ObjectMediator.Subscribe<AddSizeGrapAction>((beh, grapOb) =>
        {
            player.AddSize(beh.AddSize, beh.Duration);
        });

        ObjectMediator.Subscribe<InvictibleGrapAction>((beh, grapOb) =>
        {
            player.Invictible(beh.Duration);
        });

        if (player)
        {
            player.OnGroundTick += () =>
            {
                GameScoreSystem.AddScore(DataContainer.AnGroundBonus);
            };
        }

        checkpointSystem.OnReloadObject += (ro) =>
        {
            GrapObject grapObject = ro as GrapObject;
            if (grapObject)
            {
                AddScoreGrapAction addScore = grapObject.GetBehaviourAction<AddScoreGrapAction>();
                if (addScore != null)
                {
                    GameScoreSystem.RemoveScore(addScore.AddScore);
                }
            }
        };
    }

    private void SetupGameManager()
    {
        if (gameManager == null)
            return;

        // if (globalInputPlayer)
        //    gameManager.Init(globalInputPlayer, GameScoreSystem);
        gameManager.Init();

        gameManager.OnPhaseChange += (phase) =>
        {
            spawnManager.NextPhase();
        };

        /*gameManager.OnPhaseEnd += () =>
        {
            LeaderBoard.SaveScore($"defult", GameScoreSystem.Score);
        };*/
    }

    float lastTimeHit = 0;
    float lastTimeOneLife = 0;
    int lifeBounesCount = 0;
    bool alwaysAllCharge = true;
    private void SetupAchiv()
    {
        lastTimeHit = Time.time;
        lastTimeOneLife = -1f;
        lifeBounesCount = 0;
        alwaysAllCharge = true;

        GameScoreSystem.OnScoreChange += (score, point) =>
        {
            if (score >= 50000)            
                AchieviementSystem.ForceUnlock("BigScore");            
        };

        player.OnDamage += (container) =>
        {
            lastTimeHit = Time.time;
            if (DataContainer.HealthContainer.Value == 1)
                lastTimeOneLife = Time.time;
        };

        DataContainer.HealthContainer.OnChangeValue += (value) =>
        {
            if (value == 1)
                lastTimeOneLife = Time.time;
            else
            {
                if (Time.time - lastTimeOneLife > 120f)
                    AchieviementSystem.ForceUnlock("TwoMinuteOneLife");
            }
        };

        ObjectMediator.Subscribe<AddLifeGrapAction>((action, grapObject) =>
        {
            lifeBounesCount++;
            if (lifeBounesCount >= 10)
                AchieviementSystem.ForceUnlock("TenHealth");
        });

        stateManager.OnWin += () =>
        {
            if (Time.time - lastTimeHit > 60f)            
                AchieviementSystem.ForceUnlock("MinuteInvictible");
            if (Time.time - lastTimeHit > 60f)
                AchieviementSystem.ForceUnlock("MinuteInvictible");

            if (lifeBounesCount <= 0)
                AchieviementSystem.ForceUnlock("NoHealth");

            if (alwaysAllCharge)
                AchieviementSystem.ForceUnlock("AlwaysAllCharge");
        };

        ControllerPlayerEscape controllerPlayer = Object.FindFirstObjectByType<ControllerPlayerEscape>();
        controllerPlayer.OnGroundStart += () =>
        {
            if (controllerPlayer.IsCanFly)
                alwaysAllCharge = false;
        };
    }
}