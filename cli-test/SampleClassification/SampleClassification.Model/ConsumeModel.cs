//*****************************************************************************************
//*                                                                                       *
//* This is an auto-generated file by Microsoft ML.NET CLI (Command-Line Interface) tool. *
//*                                                                                       *
//*****************************************************************************************

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using Microsoft.ML;
using SampleClassification.Model;

namespace SampleClassification.Model
{
    public class ConsumeModel
    {
        //  Lat lagring av prediktionsmotorn (skapas endast vid behov)
        private static Lazy<PredictionEngine<ModelInput, ModelOutput>> PredictionEngine = new Lazy<PredictionEngine<ModelInput, ModelOutput>>(CreatePredictionEngine);
// Sökväg till den tränade modellfilen
        public static string MLNetModelPath = Path.GetFullPath("MLModel.zip");

       
        public static ModelOutput Predict(ModelInput input)
        {
            // Anropa prediktionsmotorn och returnera resultatet
            ModelOutput result = PredictionEngine.Value.Predict(input);
            return result;
        }
//  Funktion för skapande av prediktionsmotor
        public static PredictionEngine<ModelInput, ModelOutput> CreatePredictionEngine()
        {
           //  Skapa en ny ML-kontext
            MLContext mlContext = new MLContext();

          //  Ladda ner den tränade modellen från filen
            ITransformer mlModel = mlContext.Model.Load(MLNetModelPath, out var modelInputSchema);
                   //  Skapa en prediktionsmotor
            var predEngine = mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(mlModel);

            return predEngine;
        }
    }
}
