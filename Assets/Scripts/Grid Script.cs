using Unity.VisualScripting;
using UnityEngine;

public class GridScript : MonoBehaviour
{
    [Header("Funny flat things")]
        [SerializeField] GameObject axis;
            GameObject axisH;
            LineRenderer axisHL; // L is for Line Renderer
            GameObject axisV;
            LineRenderer axisVL; // L is for Line Renderer
        [SerializeField] GameObject big;
            GameObject[] bigsV; // V in the bigsV stands for Vertical
            LineRenderer[] bigsVL; // L is for Line Renderer
            GameObject[] bigsH; // H in the bigsH stands for Horisontal
            LineRenderer[] bigsHL; // L is for Line Renderer
        [SerializeField] GameObject small;
            GameObject[] smallsV; // V in the smallsV stands for Vertical
            GameObject[] smallsH; // H in the smallsH stands for Horisontal

    [Header("Parameters for flats")]
        float axesWidthR = 0.01f;
        [Tooltip("Width of axes in relation to screen width")]

        [SerializeField] int axesWidthP = 10;
        [Tooltip("Width of axes in pixels")]
        [SerializeField] int bigsWidthP = 10;
        [Tooltip("Width of bigs in pixels")]
        [SerializeField] int smallsWidthP = 10;
        [Tooltip("Width of smalls in pixels")]

        [SerializeField] int targetBars = 7;
        [Tooltip("How many horizontal bars on one side should be")]

        [SerializeField] int[] step = {2, 5, 10};
        [Tooltip("Ask me in person how it works, because it is so bad i cant write about it")]
        [SerializeField] int loopSize = 10;
        [Tooltip("After what value steps repiat themself")]
        [SerializeField] int[] smallForEachStep = {5, 4, 5};

    [Header("Other staff")]
        Camera mainCamera;


    LineRenderer PrepareAxis(GameObject inpAxis, int posCount = 2)
    {
        LineRenderer line = inpAxis.GetComponent<LineRenderer>();
        line.positionCount = posCount;
        return line;
    }


    void SetWidth(LineRenderer inpLine, float width)
    {
        inpLine.startWidth = width;
        inpLine.endWidth = width;
        return;
    }


    void SetWidth(LineRenderer[] inpLines, float width)
    {
        for(int i = 0; i < inpLines.Length; i++)
        {
            inpLines[i].startWidth = width;
            inpLines[i].endWidth = width;
        }
        return;
    }


    int IndexOfClosestInArray(int[] arr, float tgt)
    {
        // int minInd = 0;
        // float minDiv = float.PositiveInfinity;
        // for (int i = 0; i < arr.Length; i++)
        // {
        //     if(arr[i] >= tgt)
        //     {
        //         minInd = i;
        //         minDiv = Mathf.Abs(arr[i] - tgt);
        //     }
        // }
        // return minInd;
        for (int i = 0; i < arr.Length; i++)
        {
            if(arr[i] * targetBars >= tgt)
            {
                return i;
            }
        }
        return 0;
    }


    void SetVPosition(LineRenderer line, float x)
    {
        line.SetPosition(0, new Vector3(x, mainCamera.transform.position.y - mainCamera.orthographicSize, 0));
        line.SetPosition(1, new Vector3(x, mainCamera.transform.position.y + mainCamera.orthographicSize, 0));
    }

    void SetHPosition(LineRenderer line, float y)
    {
        line.SetPosition(0, new Vector3(mainCamera.transform.position.x - mainCamera.orthographicSize * mainCamera.aspect, y, 0));
        line.SetPosition(1, new Vector3(mainCamera.transform.position.x + mainCamera.orthographicSize * mainCamera.aspect, y, 0));
    }


    void Start()
    {
        mainCamera = Camera.main;

        axisH = Instantiate(axis, Vector3.zero, Quaternion.Euler(0, 0, 0));
        axisV = Instantiate(axis, Vector3.zero, Quaternion.Euler(0, 0, 0));
        axisHL = PrepareAxis(axisH);
        axisVL = PrepareAxis(axisV);

        bigsV = new GameObject[targetBars];
        bigsVL = new LineRenderer[targetBars];
        for (int i = 0; i < targetBars; i++)
        {
            bigsV[i] = Instantiate(big);
            bigsVL[i] = PrepareAxis(bigsV[i]);
        }
    }

    
    void Update()
    {
        axisHL.SetPosition(0, new Vector3(mainCamera.transform.position.x - mainCamera.orthographicSize * mainCamera.aspect, 0, 0));
        axisHL.SetPosition(1, new Vector3(mainCamera.transform.position.x + mainCamera.orthographicSize * mainCamera.aspect, 0, 0));

        axisVL.SetPosition(0, new Vector3(0, mainCamera.transform.position.y - mainCamera.orthographicSize, 0));
        axisVL.SetPosition(1, new Vector3(0, mainCamera.transform.position.y + mainCamera.orthographicSize, 0));

        SetWidth(axisHL, (float)axesWidthP / (float)mainCamera.pixelHeight * mainCamera.orthographicSize);
        SetWidth(axisVL, (float)axesWidthP / (float)mainCamera.pixelWidth * mainCamera.orthographicSize * mainCamera.aspect);


        int loop = 0;
        while(mainCamera.orthographicSize * mainCamera.aspect * 2 / targetBars / Mathf.Pow(loopSize, loop) >= 10)
        {
            loop++;
        }

        int indOfCurrentStepV = IndexOfClosestInArray(step, mainCamera.orthographicSize * mainCamera.aspect * 2 / Mathf.Pow(loopSize, loop));
        float somePos = 0;
        Debug.Log(indOfCurrentStepV);

        if(mainCamera.transform.position.x - mainCamera.orthographicSize * mainCamera.aspect > 0)
        {
            // Camera on the right side of axis
            while(somePos + (step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop)) < mainCamera.transform.position.x - mainCamera.orthographicSize * mainCamera.aspect)
            {
                somePos += step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop);
            }

            for (int i = 0; i < bigsVL.Length; i++)
            {
                SetVPosition(bigsVL[i], somePos + step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * (i + 1));
            }
        }
        else if(mainCamera.transform.position.x + mainCamera.orthographicSize * mainCamera.aspect < 0)
        {
            // Camera on the right side of axis
            while(somePos - (step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop)) > mainCamera.transform.position.x + mainCamera.orthographicSize * mainCamera.aspect)
            {
                somePos -= step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop);
            }

            for (int i = 0; i < bigsVL.Length; i++)
            {
                SetVPosition(bigsVL[i], somePos - step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * (i + 1));
            }
        }
        else
        {
            // Camera on the axis
            for (int i = 0; i < bigsVL.Length; i++)
            {
                if(step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * (i + 1) > mainCamera.transform.position.x + mainCamera.orthographicSize * mainCamera.aspect)
                {
                    somePos = i;
                    break;
                }
                SetVPosition(bigsVL[i], step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * (i + 1));
            }
            for (int i = 0; i < bigsVL.Length - somePos; i++)
            {
                SetVPosition(bigsVL[i + (int)somePos], -1 * step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * (i + 1));
            }
        }

        //SetWidth(bigsHL, (float)bigsWidthP / (float)mainCamera.pixelHeight * mainCamera.orthographicSize);
        SetWidth(bigsVL, (float)bigsWidthP / (float)mainCamera.pixelWidth * mainCamera.orthographicSize * mainCamera.aspect);

    }
}
