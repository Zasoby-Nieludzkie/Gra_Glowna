using UnityEngine;

 public abstract class PlayerBaseState
 {
  protected PlayerMovement player;

  protected PlayerBaseState(PlayerMovement player)
  {
   this.player = player;
  }
  public virtual void  Enter(){}
  public virtual void Update(){}
  public virtual void  Exit(){}
  
 }
