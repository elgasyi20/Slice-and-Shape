using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Vuforia;

public class TrackableAR : DefaultObserverEventHandler
{
    private bool markerDetected = false;

    public GameObject[] objectAktif;
    public GameObject UIGroup;

    protected override void OnTrackingFound()
    {
        markerDetected = true;

        for (int i = 0; i < objectAktif.Length; i++)
        {
            objectAktif[i].SetActive(i == 0);
        }

        if (UIGroup != null)
        {
            UIGroup.SetActive(true);
        }

        base.OnTrackingFound();
    }

    protected override void OnTrackingLost()
    {
        markerDetected = false;

        for (int i = 0; i < objectAktif.Length; i++)
        {
            objectAktif[i].SetActive(false);
        }

        if (UIGroup != null)
        {
            UIGroup.SetActive(false);
        }

        base.OnTrackingLost();
    }

    public bool GetMarkerStatus()
    {
        return markerDetected;
    }
}
