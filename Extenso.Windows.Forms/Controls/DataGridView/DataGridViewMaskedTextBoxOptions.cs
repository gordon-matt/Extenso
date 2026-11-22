//---------------------------------------------------------------------
//  This file is part of the Microsoft .NET Framework SDK Code Samples.
//
//  Copyright (C) Microsoft Corporation.  All rights reserved.
//
//This source code is intended only as a supplement to Microsoft
//Development Tools and/or on-line documentation.  See these other
//materials for detailed information regarding Microsoft code samples.
//
//THIS CODE AND INFORMATION ARE PROVIDED AS IS WITHOUT WARRANTY OF ANY
//KIND, EITHER EXPRESSED OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE
//IMPLIED WARRANTIES OF MERCHANTABILITY AND/OR FITNESS FOR A
//PARTICULAR PURPOSE.
//---------------------------------------------------------------------

namespace Extenso.Windows.Forms.Controls;

/// <summary>
/// Stores the foreground color applied when a masked editing control adopts a cell style.
/// </summary>
public class DataGridViewMaskedTextBoxOptions
{
    /// <summary>
    /// Holds the foreground color that <see cref="DataGridViewMaskedTextBoxEditingControl"/> applies instead of the cell style's foreground color.
    /// </summary>
    /// <remarks><see cref="DataGridViewMaskedTextBoxColumn.ForeColor"/> writes this field.</remarks>
    public static Color foreClr;
}
