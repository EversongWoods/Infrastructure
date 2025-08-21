/*
<copyright file="BGCalcEdgeView.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor.Experimental.GraphView;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcEdgeView : Edge
    {
        // public BGCalcPortView From;
        // public BGCalcPortView To;

        public BGCalcEdgeView()
        {
        }

        /*
        public BGCalcEdgeView(BGCalcPortView port1, BGCalcPortView port2)
        {
            var reverse = port2.Port.IsInput;

            if (reverse)
            {
                input = From = port2;
                output = To = port1;
            }
            else
            {
                input = From = port1;
                output = To = port2;
            }
        }
    */
    }
}