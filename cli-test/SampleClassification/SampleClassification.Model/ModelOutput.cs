//*****************************************************************************************
//*                                                                                       *
//* This is an auto-generated file by Microsoft ML.NET CLI (Command-Line Interface) tool. *
//*                                                                                       *
//*****************************************************************************************

using System;
using Microsoft.ML.Data;

namespace SampleClassification.Model
{
    public class ModelOutput
    {
        //  Förutsägelse: Modellens slutliga förutsägelse (0 = negativ, 1 = positiv)
        // ColumnName attribute is used to change the column name from
        // its default value, which is the name of the field.
        [ColumnName("PredictedLabel")]
        public String Prediction { get; set; }
        // Poäng: En array som innehåller konfidenspoängen för varje klass
// Poäng[0] = Konfidenspoäng för att texten är negativ
// Poäng[1] = Konfidenspoäng för att texten är positiv
                public float[] Score { get; set; }
    }
}
