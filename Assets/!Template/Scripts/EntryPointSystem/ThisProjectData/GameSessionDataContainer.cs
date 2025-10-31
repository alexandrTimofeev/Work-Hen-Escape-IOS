using System.Collections;
using UnityEngine;
using System;

[CreateAssetMenu(fileName = "GameSessionDataContainer", menuName = "SGames/GameSessionDataContainer")]
public class GameSessionDataContainer : ScriptableObject
{
    public IntContainer HealthContainer;
    [SerializeField] private float speedGame = 1f;
    [SerializeField] private float upSpeedAtPhase = 0.5f;
    public float TimerPhase = 5f;

    [Space]
    public int AnGroundBonus = 100;

    [Space, Header("Levels")]
    public bool IsUseLevels;
    public bool IsUseStars;
    public string StandartLevelData = "Level_2";

    [Space]
    public ProgressType progressType = ProgressType.None;
    public float distToNextPhase = -1f;
    public int ScoreNextPhase;
    public GameObject NextPhaseVFX;

    [Space]
    public TimerDirection timerDirection = TimerDirection.None;

    public float SpeedGame { get => speedGame; set { speedGame = value; OnChangeSpeedGame?.Invoke(speedGame); } }

    public Action<float> OnChangeSpeedGame;

    public GameSessionDataContainer(IntContainer healthContainer, float speedGame)
    {
        HealthContainer = healthContainer;
        SpeedGame = speedGame;
    }

    public GameSessionDataContainer Clone()
    {
        return Instantiate(this);
    }

    public void IncraiseSpeed()
    {
        SpeedGame += upSpeedAtPhase;
    }
}

public enum ProgressType { None, PosFix, DistFix, Timer }