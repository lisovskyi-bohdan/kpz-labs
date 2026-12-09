using System;
using System.Collections.Generic;

namespace LaptopBuilder.Library
{
    // Один крок збирання: назва та дія будівельника
    public class BuildStep
    {
        public string Name { get; private set; }
        public Action Execute { get; private set; }

        public BuildStep(string name, Action execute)
        {
            Name = name;
            Execute = execute;
        }
    }

    // Розпорядник: визначає, в якому порядку виконуються кроки збирання
    public class LaptopDirector
    {
        private ILaptopBuilder builder;

        public LaptopDirector(ILaptopBuilder builder)
        {
            this.builder = builder;
        }

        public void SetBuilder(ILaptopBuilder builder)
        {
            this.builder = builder;
        }

        // Послідовність кроків. Використовується як для збирання одразу,
        // так і для покрокового показу в інтерфейсі
        public List<BuildStep> GetSteps(bool withOs)
        {
            List<BuildStep> steps = new List<BuildStep>
            {
                new BuildStep("Підготовка нового корпусу (Reset)", builder.Reset),
                new BuildStep("Встановлення процесора (BuildProcessor)", builder.BuildProcessor),
                new BuildStep("Встановлення оперативної пам'яті (BuildRam)", builder.BuildRam),
                new BuildStep("Встановлення накопичувача (BuildStorage)", builder.BuildStorage),
                new BuildStep("Встановлення відеокарти (BuildGpu)", builder.BuildGpu),
                new BuildStep("Встановлення екрана (BuildDisplay)", builder.BuildDisplay),
                new BuildStep("Встановлення батареї (BuildBattery)", builder.BuildBattery)
            };
            if (withOs)
                steps.Add(new BuildStep("Встановлення операційної системи (InstallOs)", builder.InstallOs));
            return steps;
        }

        // Повне збирання: 8 кроків
        public void BuildFull()
        {
            foreach (BuildStep step in GetSteps(true))
                step.Execute();
        }

        // Збирання без операційної системи: 7 кроків
        public void BuildWithoutOs()
        {
            foreach (BuildStep step in GetSteps(false))
                step.Execute();
        }
    }
}
