var sb = new System.Text.StringBuilder();
var rng = new System.Random(1122);
double CorrHalf = 1.2;
double CorrHeight = 8.0;
double LowHeight = 6.6;
double AZ0 = -9.0;
double AZ1 = 1.0;
double total = 0.0;
int count = 0;
int i;
int k;
int n;
for (i = 0; i < 7; i++)
{
    float z = (float)(AZ0 + 0.7 + i * 1.25);
    double yA = (z > -6.1f && z < -2.9f) ? LowHeight - 0.3 : CorrHeight - 0.5;
    for (k = 0; k < 3; k++)
    {
        var a = new UnityEngine.Vector3((float)CorrHalf - 0.12f, (float)yA - k * 0.16f, z + ((float)rng.NextDouble() - 0.5f) * 0.3f);
        var b = new UnityEngine.Vector3((float)-CorrHalf + 0.12f, (float)yA - 0.22f - k * 0.14f, z + ((float)rng.NextDouble() - 0.5f) * 0.3f);
        float sag = 0.24f + (float)rng.NextDouble() * 0.22f;
        double L = 0.0; UnityEngine.Vector3 prev = a;
        for (n = 1; n <= 400; n++)
        {
            float t = n / 400f;
            var p = UnityEngine.Vector3.Lerp(a, b, t) + UnityEngine.Vector3.down * (sag * 4f * t * (1f - t));
            L += (p - prev).magnitude; prev = p;
        }
        total += L; count++;
    }
}
for (i = 0; i < 5; i++)
{
    float z = (float)(AZ0 + 1.4 + i * 1.9);
    float side = (i % 2 == 0) ? 1f : -1f;
    var a = new UnityEngine.Vector3(side * ((float)CorrHalf - 0.5f), (float)CorrHeight - 0.2f, z);
    var b = new UnityEngine.Vector3(side * ((float)CorrHalf - 0.14f), 6.24f, z);
    double L = 0.0; UnityEngine.Vector3 prev = a;
    for (n = 1; n <= 400; n++)
    {
        float t = n / 400f;
        var p = UnityEngine.Vector3.Lerp(a, b, t) + UnityEngine.Vector3.down * (0.12f * 4f * t * (1f - t));
        L += (p - prev).magnitude; prev = p;
    }
    total += L; count++;
}
for (i = 0; i < 5; i++)
{
    float z = (float)(AZ0 + 1.1 + i * 1.9);
    var top = new UnityEngine.Vector3((float)-CorrHalf + 0.2f, (float)CorrHeight - 0.45f, z);
    var a = top;
    var b = top + new UnityEngine.Vector3(0.22f, 0f, 0f);
    double L = 0.0; UnityEngine.Vector3 prev = a;
    for (n = 1; n <= 400; n++)
    {
        float t = n / 400f;
        var p = UnityEngine.Vector3.Lerp(a, b, t) + UnityEngine.Vector3.down * (0.85f * 4f * t * (1f - t));
        L += (p - prev).magnitude; prev = p;
    }
    total += L; count++;
    a = top + new UnityEngine.Vector3(0.22f, 0f, 0f);
    b = top + new UnityEngine.Vector3(0.18f - 0f, -1.3f, 0.2f) + new UnityEngine.Vector3(0f, 0f, 0f);
    L = 0.0; prev = a;
    for (n = 1; n <= 400; n++)
    {
        float t = n / 400f;
        var p = UnityEngine.Vector3.Lerp(a, b, t) + UnityEngine.Vector3.down * (0.35f * 4f * t * (1f - t));
        L += (p - prev).magnitude; prev = p;
    }
    total += L; count++;
}
for (i = 0; i < 6; i++)
{
    float z = (float)(AZ0 + 1.9 + i * 1.4);
    float ax = ((float)rng.NextDouble() - 0.5f) * 1.4f;
    rng.NextDouble(); rng.NextDouble(); rng.NextDouble();
    total += 0.6; count++;
}
double corridor = AZ1 - AZ0;
sb.AppendLine("studyCables=" + count);
sb.AppendLine("studyCableLengthM=" + total.ToString("0.00"));
sb.AppendLine("studyCorridorM=" + corridor.ToString("0.00"));
sb.AppendLine("studyDensityPerM=" + (total / corridor).ToString("0.000"));
return sb.ToString();
