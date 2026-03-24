using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using EazyEngine.UI;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityExtensions;

public class EazyGroupTabNGUI : MonoBehaviour {
    [SerializeField] private List<EazyTabNGUI> groupTab;
    [SerializeField] private List<Transform> groupLayer;
    public bool pageSwapTween;
    [ShowIf("pageSwapTween")] public RectTransform viewPort;
    [SerializeField] public UnityEventInt onChooseIndex;
    int currentTab;
    [SerializeField] private bool AtleastOneTabChoosed;
    public bool bringToFrontOnSelect;
    public int defaultTab;

    public int CurrentTab
    {
        get { return currentTab; }

        set { currentTab = value; }
    }

    public List<Transform> GroupLayer
    {
        get { return groupLayer; }
    }

    public List<EazyTabNGUI> GroupTab
    {
        get
        {
            if (groupTab == null)
            {
                groupTab = new List<EazyTabNGUI>();
            }

            return groupTab;
        }
    }

    public bool isLockOnEnable = false;
    public bool performOnEnable = true;
    public bool refreshPageOnEnable = false;
    public bool useCanvasGroupHide = false; //thêm
    public bool useCanvas = false; //thêm
    bool isFirst = true;

    private void OnEnable()
    {
        reloadTabs();
        if (AtleastOneTabChoosed)
        {
            if (!isFirst && !isLockOnEnable)
            {
                if (currentTab != 0 && !refreshPageOnEnable) return;
                changeTab(0, performOnEnable);
            }
        }
        else if (refreshPageOnEnable)
        {
            foreach (var tab in GroupTab)
            {
                tab.Pressed = false;
            }
        }
    }

    // Use this for initialization
    public virtual void Start()
    {
        isFirst = false;
        reloadTabs();
        if (currentTab != 0) return;
        if (AtleastOneTabChoosed)
        {
            changeTab(defaultTab, performOnEnable);
        }
    }


    public void reloadTabs()
    {
        for (int i = 0; i < GroupTab.Count; i++)
        {
            GroupTab[i].Index = i;
            GroupTab[i].ParentTab = this;
            //  GroupTab[i].UnregisterClick();
            //  GroupTab[i].RegisterClickTab();
        }
    }

    public void changeTab(int index, bool performAction = true)
    {
        if (onChooseIndex != null && performAction)
        {
            onChooseIndex.Invoke(index);
        }

        if (pageSwapTween && CurrentTab != index)
        {
            Vector3[] corner = new Vector3[4];
            viewPort.GetWorldCorners(corner);
            var width = Mathf.Abs(corner[0].x - corner[3].x);
            if (index >= 0 && index < GroupLayer.Count)
            {
                GroupLayer[index].transform.position =
                    viewPort.transform.transform.position - (new Vector3(width, 0, 0) * (index < CurrentTab ? 1 : -1));
                GroupLayer[index].transform.DOMove(viewPort.transform.position, 0.4f).SetEase(Ease.OutExpo);
            }

            if (CurrentTab >= 0)
                GroupLayer[CurrentTab]
                    .DOMove(
                        viewPort.transform.transform.position +
                        (new Vector3(width, 0, 0) * (index < CurrentTab ? 1 : -1)), 0.4f)
                    .SetEase(Ease.OutExpo);
        }

        CurrentTab = index;
        for (int i = 0; i < GroupLayer.Count; i++)
        {
            if (GroupLayer[i] != null && i != index)
            {
                if (GroupLayer[i].gameObject.activeSelf)
                {
                    var uielement = GroupLayer[i].gameObject.GetComponent<UIElement>();
                    if (uielement)
                    {
                        uielement.close();
                        continue;
                    }
                }

                if (useCanvasGroupHide && GroupLayer[i].gameObject.GetComponent<CanvasGroup>() != null)
                {
                    GroupLayer[i].gameObject.GetComponent<CanvasGroup>().alpha = 0f;
                    GroupLayer[i].gameObject.GetComponent<CanvasGroup>().interactable = false;
                    GroupLayer[i].gameObject.GetComponent<CanvasGroup>().blocksRaycasts = false;
                }
                else if (useCanvas && GroupLayer[i].gameObject.GetComponent<Canvas>() != null)
                {
                    GroupLayer[i].gameObject.GetComponent<Canvas>().enabled = false;
                }
                else
                {
                    GroupLayer[i].gameObject.SetActive(false);
                }
            }
        }

        if (GroupLayer.Count > 0 && index < GroupLayer.Count)
        {
            if (GroupLayer[index] != null)
            {
                var uielement = GroupLayer[index].gameObject.GetComponent<UIElement>();

                if (useCanvasGroupHide && GroupLayer[index].gameObject.GetComponent<CanvasGroup>() != null)
                {
                    GroupLayer[index].gameObject.GetComponent<CanvasGroup>().alpha = 1f;
                    GroupLayer[index].gameObject.GetComponent<CanvasGroup>().interactable = true;
                    GroupLayer[index].gameObject.GetComponent<CanvasGroup>().blocksRaycasts = true;
                }
                else if (useCanvas && GroupLayer[index].gameObject.GetComponent<Canvas>() != null)
                {
                    GroupLayer[index].gameObject.GetComponent<Canvas>().enabled = true;
                }

                if (uielement)
                {
                    uielement.show();
                }
                else
                {
                    GroupLayer[index].gameObject.SetActive(true);
                }
            }
        }

        for (int i = 0; i < GroupTab.Count; i++)
        {
            if (i == index)
            {
                GroupTab[i].Pressed = (true);
                if (bringToFrontOnSelect)
                {
                    GroupTab[i].rectTransform().SetAsLastSibling();
                }
            }
            else
            {
                GroupTab[i].Pressed = (false);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
    }
}
