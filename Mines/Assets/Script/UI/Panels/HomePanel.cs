using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

public class HomePanel : BasePanel
{
    public Button customButton;
    public override void OnInit(AsyncOperationHandle handle)
    {
        base.OnInit(handle);
        if (customButton != null) 
        {
            customButton.onClick.AddListener(() => 
            {
                SceneLoader.Instance.LoadScene("CustomScene"); 
            });
        }
    }

    public override void OnOpen(params object[] args)
    {
        base.OnOpen(args);
    }

    public override void OnPause()
    {
        base.OnPause();
    }

    public override void OnResume()
    {
        base.OnResume();
    }

    public override void OnClose()
    {
        base.OnClose();
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
    }

}
