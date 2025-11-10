
//  Copyright (c) Microsoft Corporation.  All Rights Reserved.

using System;
using System.Web.Services;

namespace Microsoft.Samples.WCFClientInteropASMX
{
	/// <summary>
	/// Simple ASMX Calculator Web Service.
	/// </summary>
    public class CalculatorService
    {
        public double Add(double n1, double n2)
        {
            return n1 + n2;
        }
        public double Subtract(double n1, double n2)
        {
            return n1 - n2;
        }
        public double Multiply(double n1, double n2)
        {
            return n1 * n2;
        }
        public double Divide(double n1, double n2)
        {
            return n1 / n2;
        }
    }

}
