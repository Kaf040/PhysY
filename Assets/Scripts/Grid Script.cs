using System.Linq;
using TMPro;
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
            LineRenderer[] smallsVL;
            GameObject[] smallsH; // H in the smallsH stands for Horisontal
            LineRenderer[] smallsHL;

    [Header("Parameters for flats")]
        float axesWidthR = 0.01f;
        [Tooltip("Width of axes in relation to screen width")]

        [SerializeField] int axesWidthP = 10;
        [Tooltip("Width of axes in pixels")]
        [SerializeField] int bigsWidthP = 10;
        [Tooltip("Width of bigs in pixels")]
        [SerializeField] int smallsWidthP = 10;
        [Tooltip("Width of smalls in pixels")]

        [SerializeField] float axisDepth = 0;
        [SerializeField] float bigsDepth = 1;
        [SerializeField] float smallsDepth = 2;

        [SerializeField] int targetBars = 7;
        [Tooltip("How many horizontal bars on one side should be")]

        [SerializeField] int[] step = {2, 5, 10};
        [Tooltip("Ask me in person how it works, because it is so bad i cant write about it")]
        [SerializeField] int loopSize = 10;
        [Tooltip("After what value steps repiat themself")]
        [SerializeField] int[] smallForEachStep = {5, 4, 5};
    [Header("Text")]
        TextMeshProUGUI textZ;
        TextMeshProUGUI[] textV;
        TextMeshProUGUI[] textH;

    [Header("Other staff")]
        Camera mainCamera;
        [SerializeField] GameObject textTemplane;


    LineRenderer PrepareLine(GameObject inpAxis, int posCount = 2)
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
        for (int i = 0; i < arr.Length; i++)
        {
            if(arr[i] * targetBars >= tgt)
            {
                return i;
            }
        }
        return 0;
    }


    void SetVPosition(LineRenderer line, float x, float z = 0)
    {
        line.SetPosition(0, new Vector3(x, mainCamera.transform.position.y - mainCamera.orthographicSize, z));
        line.SetPosition(1, new Vector3(x, mainCamera.transform.position.y + mainCamera.orthographicSize, z));
    }

    void SetHPosition(LineRenderer line, float y, float z = 0)
    {
        line.SetPosition(0, new Vector3(mainCamera.transform.position.x - mainCamera.orthographicSize * mainCamera.aspect, y, z));
        line.SetPosition(1, new Vector3(mainCamera.transform.position.x + mainCamera.orthographicSize * mainCamera.aspect, y, z));
    }


    void Start()
    {
        mainCamera = Camera.main;
        Canvas mainCanvas = GameObject.Find("Canvas").GetComponent<Canvas>();

        axisH = Instantiate(axis, Vector3.zero, Quaternion.Euler(0, 0, 0));
        axisV = Instantiate(axis, Vector3.zero, Quaternion.Euler(0, 0, 0));
        axisHL = PrepareLine(axisH);
        axisVL = PrepareLine(axisV);
        textZ = Instantiate(textTemplane, mainCanvas.transform).GetComponent<TextMeshProUGUI>();

        bigsV = new GameObject[targetBars];
        bigsVL = new LineRenderer[targetBars];
        textV = new TextMeshProUGUI[targetBars];
        for (int i = 0; i < targetBars; i++)
        {
            bigsV[i] = Instantiate(big);
            bigsVL[i] = PrepareLine(bigsV[i]);
            textV[i] = Instantiate(textTemplane, mainCanvas.transform).GetComponent<TextMeshProUGUI>();
        }

        bigsH = new GameObject[targetBars];
        bigsHL = new LineRenderer[targetBars];
        textH = new TextMeshProUGUI[targetBars];
        for (int i = 0; i < targetBars; i++)
        {
            bigsH[i] = Instantiate(big);
            bigsHL[i] = PrepareLine(bigsH[i]);
            textH[i] = Instantiate(textTemplane, mainCanvas.transform).GetComponent<TextMeshProUGUI>();
        }

        smallsV = new GameObject[(targetBars + 2) * smallForEachStep.Max()];
        smallsVL = new LineRenderer[(targetBars + 2) * smallForEachStep.Max()];
        for (int i = 0; i < (targetBars + 2) * smallForEachStep.Max(); i++)
        {
            smallsV[i] = Instantiate(small);
            smallsVL[i] = PrepareLine(smallsV[i]);
        }

        smallsH = new GameObject[(targetBars + 2) * smallForEachStep.Max()];
        smallsHL = new LineRenderer[(targetBars + 2) * smallForEachStep.Max()];
        for (int i = 0; i < (targetBars + 2) * smallForEachStep.Max(); i++)
        {
            smallsH[i] = Instantiate(small);
            smallsHL[i] = PrepareLine(smallsH[i]);
        }
    }

    
    void Update()
    {
        float toPixelsV = mainCamera.pixelWidth / (mainCamera.orthographicSize * mainCamera.aspect * 2);
        float toPixelsH = mainCamera.pixelHeight / (mainCamera.orthographicSize * 2);

        axisHL.SetPosition(0, new Vector3(mainCamera.transform.position.x - mainCamera.orthographicSize * mainCamera.aspect, 0, axisDepth));
        axisHL.SetPosition(1, new Vector3(mainCamera.transform.position.x + mainCamera.orthographicSize * mainCamera.aspect, 0, axisDepth));

        axisVL.SetPosition(0, new Vector3(0, mainCamera.transform.position.y - mainCamera.orthographicSize, axisDepth));
        axisVL.SetPosition(1, new Vector3(0, mainCamera.transform.position.y + mainCamera.orthographicSize, axisDepth));

        SetWidth(axisHL, (float)axesWidthP / (float)mainCamera.pixelHeight * mainCamera.orthographicSize);
        SetWidth(axisVL, (float)axesWidthP / (float)mainCamera.pixelWidth * mainCamera.orthographicSize * mainCamera.aspect);


        int loop = 0;
        while(mainCamera.orthographicSize * mainCamera.aspect * 2 / targetBars / Mathf.Pow(loopSize, loop) >= 10)
        {
            loop++;
        }

        int indOfCurrentStepV = IndexOfClosestInArray(step, mainCamera.orthographicSize * mainCamera.aspect * 2 / Mathf.Pow(loopSize, loop));
        int indOfCurrentStepH = indOfCurrentStepV;
        float currentSmallStepV = step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) / (smallForEachStep[indOfCurrentStepV] + 1);
        float currentSmallStepH = step[indOfCurrentStepH] * Mathf.Pow(loopSize, loop) / (smallForEachStep[indOfCurrentStepH] + 1);
        float somePosV = 0;
        float somePosH = 0;


        /*
        if(mainCamera.transform.position.x - mainCamera.orthographicSize * mainCamera.aspect > 0)
        {
            // Camera on the right side of axis
            while(somePosV + (step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop)) < mainCamera.transform.position.x - mainCamera.orthographicSize * mainCamera.aspect)
            {
                somePosV += step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop);
            }
            
            for (int i = 0; i < bigsVL.Length; i++)
            {
                SetVPosition(bigsVL[i], somePosV + step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * (i + 1), bigsDepth);

                for(int j = 0; j < smallForEachStep[indOfCurrentStepV]; j++)
                {
                        SetVPosition(smallsVL[i * smallForEachStep[indOfCurrentStepV] + j], somePosV + step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * i + currentSmallStepV * (j + 1), smallsDepth);
                }

                textV[i].text = (somePosV + step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * (i + 1)).ToString();
                textV[i].rectTransform.localPosition = new Vector3(( -mainCamera.transform.position.x  - currentSmallStepV / 2 + somePosV + step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * (i + 1)) * toPixelsV, Mathf.Clamp((-mainCamera.transform.position.y - currentSmallStepV / 2)* toPixelsV, mainCamera.pixelHeight * -0.4f, mainCamera.pixelHeight * 0.5f));
            }

            for(int j = 0; j < smallForEachStep[indOfCurrentStepV]; j++)
            {
                    SetVPosition(smallsVL[bigsVL.Length * smallForEachStep[indOfCurrentStepV] + j], somePosV + step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * bigsVL.Length + currentSmallStepV * (j + 1), smallsDepth);
            }
        }
        else if(mainCamera.transform.position.x + mainCamera.orthographicSize * mainCamera.aspect < 0)
        {
            // Camera on the right side of axis
            while(somePosV - (step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop)) > mainCamera.transform.position.x + mainCamera.orthographicSize * mainCamera.aspect)
            {
                somePosV -= step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop);
            }

            for (int i = 0; i < bigsVL.Length; i++)
            {
                SetVPosition(bigsVL[i], somePosV - step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * (i + 1), bigsDepth);

                for(int j = 0; j < smallForEachStep[indOfCurrentStepV]; j++)
                {
                        SetVPosition(smallsVL[i * smallForEachStep[indOfCurrentStepV] + j], somePosV - step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * i - currentSmallStepV * (j + 1), smallsDepth);
                }
                textV[i].text = (somePosV - step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * (i + 1)).ToString();
                textV[i].rectTransform.localPosition = new Vector3(( -mainCamera.transform.position.x  - currentSmallStepV / 2 + somePosV - step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * (i + 1)) * toPixelsV, Mathf.Clamp((-mainCamera.transform.position.y - currentSmallStepV / 2)* toPixelsV, mainCamera.pixelHeight * -0.4f, mainCamera.pixelHeight * 0.5f));
            }
            
            for(int j = 0; j < smallForEachStep[indOfCurrentStepV]; j++)
            {
                    SetVPosition(smallsVL[bigsVL.Length * smallForEachStep[indOfCurrentStepV] + j], somePosV - step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * bigsVL.Length - currentSmallStepV * (j + 1), smallsDepth);
            }
        }
        else
        {
            // Camera on the axis
            for (int i = 0; i < bigsVL.Length; i++)
            {
                for(int j = 0; j < smallForEachStep[indOfCurrentStepV]; j++)
                {
                        SetVPosition(smallsVL[i * smallForEachStep[indOfCurrentStepV] + j], step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * i + currentSmallStepV * (j + 1), smallsDepth);
                }

                if(step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * (i + 1) > mainCamera.transform.position.x + mainCamera.orthographicSize * mainCamera.aspect)
                {
                    somePosV = i;
                    break;
                }
                
                SetVPosition(bigsVL[i], step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * (i + 1), bigsDepth);
            }

            for (int i = 0; i < bigsVL.Length - somePosV; i++)
            {
                SetVPosition(bigsVL[i + (int)somePosV], -1 * step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * (i + 1), bigsDepth);

                for(int j = 0; j < smallForEachStep[indOfCurrentStepV]; j++)
                {
                        SetVPosition(smallsVL[(i + (int)somePosV + 1) * smallForEachStep[indOfCurrentStepV] + j], -1 * step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * i - currentSmallStepV * (j + 1), smallsDepth);
                }
            }
            for(int j = 0; j < smallForEachStep[indOfCurrentStepV]; j++)
            {
                    SetVPosition(smallsVL[(bigsVL.Length + 1) * smallForEachStep[indOfCurrentStepV] + j], -1 * step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * (bigsVL.Length - somePosV) - currentSmallStepV * (j + 1), smallsDepth);
            }
        }
        */

        while(somePosV - step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) > mainCamera.transform.position.x - mainCamera.orthographicSize * mainCamera.aspect)
        {
            somePosV -= step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop);
        }

        while(somePosV + step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) < mainCamera.transform.position.x - mainCamera.orthographicSize * mainCamera.aspect)
        {
            somePosV += step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop);
        }

        for (int i = 0; i < bigsVL.Length; i++)
        {
            SetVPosition(bigsVL[i], somePosV + step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * (i + 1), bigsDepth);

            for(int j = 0; j < smallForEachStep[indOfCurrentStepV]; j++)
            {
                    SetVPosition(smallsVL[i * smallForEachStep[indOfCurrentStepV] + j], somePosV + step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * i + currentSmallStepV * (j + 1), smallsDepth);
            }

            textV[i].text = (somePosV + step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * (i + 1)).ToString();
            textV[i].rectTransform.localPosition = new Vector3(( -mainCamera.transform.position.x  - currentSmallStepV / 2 + somePosV + step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * (i + 1)) * toPixelsV, Mathf.Clamp((-mainCamera.transform.position.y - currentSmallStepV / 2)* toPixelsV, mainCamera.pixelHeight * -0.4f, mainCamera.pixelHeight * 0.5f));
        }

        for(int j = 0; j < smallForEachStep[indOfCurrentStepV]; j++)
        {
                SetVPosition(smallsVL[bigsVL.Length * smallForEachStep[indOfCurrentStepV] + j], somePosV + step[indOfCurrentStepV] * Mathf.Pow(loopSize, loop) * bigsVL.Length + currentSmallStepV * (j + 1), smallsDepth);
        }


        if(smallForEachStep[indOfCurrentStepV] < smallForEachStep.Max())
        {
            for(int k = bigsVL.Length * smallForEachStep[indOfCurrentStepV]; k < smallsVL.Length; k++)
            {
                SetVPosition(smallsVL[k], 0, mainCamera.transform.position.z - 1);
            }
        }


        if(mainCamera.transform.position.y - mainCamera.orthographicSize> 0)
        {
            // Camera above the axis
            while(somePosH + (step[indOfCurrentStepH] * Mathf.Pow(loopSize, loop)) < mainCamera.transform.position.y - mainCamera.orthographicSize)
            {
                somePosH += step[indOfCurrentStepH] * Mathf.Pow(loopSize, loop);
            }
            

            for (int i = 0; i < bigsHL.Length; i++)
            {
                SetHPosition(bigsHL[i], somePosH + step[indOfCurrentStepH] * Mathf.Pow(loopSize, loop) * (i + 1), bigsDepth);

                for(int j = 0; j < smallForEachStep[indOfCurrentStepH]; j++)
                {
                        SetHPosition(smallsHL[i * smallForEachStep[indOfCurrentStepH] + j], somePosH + step[indOfCurrentStepH] * Mathf.Pow(loopSize, loop) * i + currentSmallStepH * (j + 1), smallsDepth);
                }
            }
        }
        else if(mainCamera.transform.position.y + mainCamera.orthographicSize < 0)
        {
            // Camera below the axis
            while(somePosH - (step[indOfCurrentStepH] * Mathf.Pow(loopSize, loop)) > mainCamera.transform.position.y + mainCamera.orthographicSize)
            {
                somePosH -= step[indOfCurrentStepH] * Mathf.Pow(loopSize, loop);
            }

            for (int i = 0; i < bigsHL.Length; i++)
            {
                SetHPosition(bigsHL[i], somePosH - step[indOfCurrentStepH] * Mathf.Pow(loopSize, loop) * (i + 1), bigsDepth);

                for(int j = 0; j < smallForEachStep[indOfCurrentStepH]; j++)
                {
                        SetHPosition(smallsHL[i * smallForEachStep[indOfCurrentStepH] + j], somePosH - step[indOfCurrentStepH] * Mathf.Pow(loopSize, loop) * i - currentSmallStepH * (j + 1), smallsDepth);
                }
            }
        }
        else
        {
            // Camera on the axis
            for (int i = 0; i < bigsHL.Length; i++)
            {
                for(int j = 0; j < smallForEachStep[indOfCurrentStepH]; j++)
                {
                        SetHPosition(smallsHL[i * smallForEachStep[indOfCurrentStepH] + j], step[indOfCurrentStepH] * Mathf.Pow(loopSize, loop) * i + currentSmallStepH * (j + 1), smallsDepth);
                }

                if(step[indOfCurrentStepH] * Mathf.Pow(loopSize, loop) * (i + 1) > mainCamera.transform.position.y + mainCamera.orthographicSize)
                {
                    somePosH = i;
                    break;
                }
                SetHPosition(bigsHL[i], step[indOfCurrentStepH] * Mathf.Pow(loopSize, loop) * (i + 1), bigsDepth);
            }
            for (int i = 0; i < bigsHL.Length - somePosH; i++)
            {
                SetHPosition(bigsHL[i + (int)somePosH], -1 * step[indOfCurrentStepH] * Mathf.Pow(loopSize, loop) * (i + 1), bigsDepth);

                for(int j = 0; j < smallForEachStep[indOfCurrentStepH]; j++)
                {
                        SetHPosition(smallsHL[(i + (int)somePosH + 1) * smallForEachStep[indOfCurrentStepH] + j], -1 * step[indOfCurrentStepH] * Mathf.Pow(loopSize, loop) * i - currentSmallStepH * (j + 1), smallsDepth);
                }
            }
        }

        if(smallForEachStep[indOfCurrentStepH] < smallForEachStep.Max())
        {
            for(int k = bigsHL.Length * smallForEachStep[indOfCurrentStepH]; k < smallsHL.Length; k++)
            {
                SetHPosition(smallsHL[k], 0, mainCamera.transform.position.z - 1);
            }
        }

        SetWidth(bigsHL, (float)bigsWidthP / (float)mainCamera.pixelHeight * mainCamera.orthographicSize);
        SetWidth(bigsVL, (float)bigsWidthP / (float)mainCamera.pixelWidth * mainCamera.orthographicSize * mainCamera.aspect);

        SetWidth(smallsHL, (float)smallsWidthP / (float)mainCamera.pixelHeight * mainCamera.orthographicSize);
        SetWidth(smallsVL, (float)smallsWidthP / (float)mainCamera.pixelWidth * mainCamera.orthographicSize * mainCamera.aspect);

    }
}
