using System;
using System.IO;
using System.Globalization;
using System.Collections.Generic;

public static class EnemyCsvReader
{
    public static List<EnemyStats> Read(string filePath)
    {
        List<EnemyStats> enemies = new List<EnemyStats>();
        StreamReader reader = new StreamReader(filePath);
        reader.ReadLine();

        while (!reader.EndOfStream)
        {
            string line = reader.ReadLine();

            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] columns = line.Split(',');
            string enemyName = columns[0].Trim();
            float enemyHealth = float.Parse(columns[1], CultureInfo.InvariantCulture);
            float enemySpeed = float.Parse(columns[2], CultureInfo.InvariantCulture);
            float enemyDamage = float.Parse(columns[3], CultureInfo.InvariantCulture);
            float enemyAttackDistance = float.Parse(columns[4], CultureInfo.InvariantCulture);
            float points = float.Parse(columns[5], CultureInfo.InvariantCulture);
            EnemyType enemyType = Enum.Parse<EnemyType>(columns[6]);


            EnemyStats enemystats = new EnemyStats(enemyType, enemyName, enemyHealth, enemySpeed, enemyDamage, enemyAttackDistance, points);
            enemies.Add(enemystats);
        }

        return enemies;
    }
}