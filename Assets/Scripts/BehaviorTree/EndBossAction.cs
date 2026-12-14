using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Core;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "EndBoss", story: "Spawn exit zone", category: "Action", id: "9b41322e970f75cb3903a379c901b099")]
public partial class EndBossAction : Action
{

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        GameManager.Instance.AbleEndArean();
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

