//*****************************************************************************************
//*                                                                                       *
//* This is an auto-generated file by Microsoft ML.NET CLI (Command-Line Interface) tool. *
//*                                                                                       *
//*****************************************************************************************

using Microsoft.ML.Data;

namespace SampleClassification.Model
{
    public class ModelInput
    {
        //  Kolumn0: Representerar textkolumnen i träningsdata
        // LoadColumn(0): Detta fält läses från den första kolumnen i datafilen.
        [ColumnName("col0"), LoadColumn(0)]
        public string Col0 { get; set; }// Texten som ska analyseras

//  Kolumn 1: Representerar klassificeringskolumnen i träningsdata (0 eller 1)
        [ColumnName("col1"), LoadColumn(1)]
        public string Col1 { get; set; }//  Faktisk klassificering från träningsdata


    }
}
