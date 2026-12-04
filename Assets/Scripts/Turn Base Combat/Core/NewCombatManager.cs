using System;
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;


[Serializable, Flags]
public enum PlayerAction
{
    None = 0,
    AguaBendita = 1,
    Cruz = 2,
    Rosario = 3,
    Talisman = 4
}



public class NewCombatManager : MonoBehaviour
{
    public enum CombatState
    {
       // WaitingForDoll,
        // player turn states

        WaitForAction,
        PlayerAction,
        EnemyReact,
        CheckWin,
        // enemy turn states

        EnemyAction,
        PlayerReact,
        CheckLose,
        // is win or lose

        Win,
        Lose

    }

    [Header("Combat Settings")]
    public CombatState currentState;

    [Header("Characters")]
    public NewHealthComponent player;
    public NewHealthComponent enemy;

    [Header("Enemy Settings")]
    public int enemyDamage = 2;

    [Header("Status Effects")]
    private int AguaBendita = 0;

    [Header("Combat Timing")]
    public float actionDelay = 1f;

    [Header("Combat UI")]
    public CombatMessageUI combatMessageUI;

    [Header("Player Movement")]
    public Player playerMovement;

    [Header("End Combat UI")]
    public GameObject winPanel;
    public GameObject losePanel;



    private PlayerAction playerAction;

    public void StartCombat()
    {
        Debug.Log("StartCombat fue llamado.");
        Debug.Log("Estado actual: " + currentState);

       /* if (currentState != CombatState.WaitingForDoll)
        {
            Debug.LogWarning("No se puede iniciar: el estado no es WaitingForDoll.");
            return;
        }*/

        ChangeState(CombatState.WaitForAction);

       // Debug.Log("¡La muñeca ha desbloqueado el combate!");
        Debug.Log("¡Comienza el combate!");
        Debug.Log("Turno del jugador.");

        StartCoroutine(CombatLoop());
    }




    private void Start()
    {

        winPanel.SetActive(false);
        losePanel.SetActive(false);

        //currentState = CombatState.WaitingForDoll;

        Debug.Log("Escena de combate cargada.");

        StartCombat();

        if (playerMovement != null)
        {
            playerMovement.enabled = false;
        }

    }


    public void MainMenu()
    {
        SceneManager.LoadScene("MenuInicio");
    }

    public void RetryCombat()
    {
        SceneManager.LoadScene("FinalCombat");
    }


    private IEnumerator CombatLoop()
    {
        while (currentState != CombatState.Win &&
               currentState != CombatState.Lose)
        {
            switch (currentState)
            {
                /*case CombatState.WaitingForDoll:
                    yield return null;
                    break;*/

                case CombatState.WaitForAction:

                    while (playerAction == PlayerAction.None)
                    {
                        yield return null;
                    }

                    ChangeState(CombatState.PlayerAction);

                    yield return new WaitForSeconds(actionDelay);
                    break;

                case CombatState.PlayerAction:

                    ExecutePlayerAction();

                    yield return new WaitForSeconds(actionDelay);
                    break;

                case CombatState.EnemyReact:

                    ChangeState(CombatState.CheckWin);

                    yield return new WaitForSeconds(actionDelay);
                    break;

                case CombatState.CheckWin:

                    if (enemy.IsDead)
                    {
                        ChangeState(CombatState.Win);
                    }
                    else
                    {
                        ChangeState(CombatState.EnemyAction);
                    }

                    yield return new WaitForSeconds(actionDelay);
                    break;

                case CombatState.EnemyAction:

                    player.TakeDamage(enemyDamage);
                    ChangeState(CombatState.PlayerReact);

                    yield return new WaitForSeconds(actionDelay);
                    break;

                case CombatState.PlayerReact:

                    ApplyHolyWaterDamage();
                    ChangeState(CombatState.CheckLose);

                    yield return new WaitForSeconds(actionDelay);
                    break;

                case CombatState.CheckLose:

                    if (player.IsDead)
                    {
                        ChangeState(CombatState.Lose);
                    }
                    else if (enemy.IsDead)
                    {
                        ChangeState(CombatState.Win);
                    }
                    else
                    {
                        ChangeState(CombatState.WaitForAction);
                    }

                    yield return new WaitForSeconds(actionDelay);
                    break;

                default:
                    yield return null;
                    break;
            }
        }
    }


    public void SelectAguaBendita()
    {
        ChoseAction(PlayerAction.AguaBendita);
    }

    public void SelectCruz()
    {
        ChoseAction(PlayerAction.Cruz);
    }

    public void SelectRosario()
    {
        ChoseAction(PlayerAction.Rosario);
    }

    public void SelectTalisman()
    {
        ChoseAction(PlayerAction.Talisman);
    }



    private void ExecutePlayerAction()
    {
        switch (playerAction)
        {
            case PlayerAction.AguaBendita:
                AguaBendita += 3;
                Debug.Log("¡Agua bendita aplicada!");
                break;

            case PlayerAction.Cruz:
                enemy.TakeDamage(2);
                Debug.Log("¡Has utilizado la Cruz!");
                break;

            case PlayerAction.Rosario:
                enemy.TakeDamage(3);
                Debug.Log("¡Has utilizado el Rosario!");
                break;

            case PlayerAction.Talisman:
                enemy.TakeDamage(4);
                Debug.Log("¡Has utilizado el Talismán!");
                break;

            default:
                return;
        }

        ChangeState(CombatState.EnemyReact);
    }

    private void ApplyHolyWaterDamage()
{
    if (AguaBendita <= 0)
        return;

    enemy.TakeDamage(1);
    AguaBendita--;

    Debug.Log("El agua bendita causa 1 de daño.");
}


    public void ChoseAction(PlayerAction Action)
    {
        if (currentState != CombatState.WaitForAction)
            return;

        if (playerAction != PlayerAction.None)
            return;

        playerAction = Action;
    }

    public void ChangeState(CombatState NextState)
    {
        currentState = NextState;

        Debug.Log("Cambio de estado: " + currentState);

        switch (currentState)
        {
           /* case CombatState.WaitingForDoll:
                return;*/
            case CombatState.WaitForAction:
                combatMessageUI.ShowMessage("¡Turno del jugador!");
                return;
            case CombatState.PlayerAction:
                combatMessageUI.ShowMessage("¡El jugador está atacando!");
                return;
            case CombatState.EnemyReact:
                combatMessageUI.ShowMessage("¡Turno del enemigo!");
                playerAction = PlayerAction.None;
                return;
            case CombatState.CheckWin:
                return;
            case CombatState.EnemyAction:
                combatMessageUI.ShowMessage("¡El enemigo está atacando!");
                return;
            case CombatState.PlayerReact:
                return;
            case CombatState.CheckLose:
                return;
            case CombatState.Win:
                winPanel.SetActive(true);
                combatMessageUI.ShowMessage("¡Has derrotado a Elena!");
                return;

            case CombatState.Lose:
                losePanel.SetActive(true);
                combatMessageUI.ShowMessage("¡Has sido derrotado!");
                return;


        }
    }
}
