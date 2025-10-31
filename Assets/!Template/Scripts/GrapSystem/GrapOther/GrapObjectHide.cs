using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrapObjectHide : GrapObject, ICheckpointObject
{
    private CheckpointSystem checkpointSystem;

    public void InitCheckpoint(CheckpointSystem checkpointSystem)
    {
        this.checkpointSystem = checkpointSystem;
    }

    protected override void DeliteImmidiatly()
    {
        gameObject.SetActive(false);
        CheckHide();
    }

    public void Show()
    {
        if (IsActive)
            return;

        gameObject.SetActive(true);
        IsActive = true;
        gameObject.GetComponent<Collider2D>().enabled = true;
    }

    public void Reload()
    {
        Show();
    }

    public void CheckHide()
    {
        if (checkpointSystem != null)
            checkpointSystem.HideCheckpointObject(this);
    }
}
