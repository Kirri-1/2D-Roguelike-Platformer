using UnityEngine;
using PeachyTween;
using DebugHelper.DebugListManagerN;
using System;

public class TestTween : MonoBehaviour
{

    Action<float> testingTween;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TestTweenVoid();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TestTweenVoid()
    {
        EaseFuncFactory.ReferenceEquals(gameObject, gameObject);
        EaseFuncFactory.CreatePunch(5, 3f, 5f);

        //Peachy.Tween(5234, 0000, 5f, testingTween);
        //Peachy.
        DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
        {
            message = "Tween did...something. hopefully you can find out what it did",
            category = DebugListManager.DebugCategory.Warning,
            channelName = "TestTween",
            sourceComponent = this
        });
    }
}
