using System.Text.Json;

namespace ShopMind.Services.Helpers;

/// <summary>
/// Tiện ích toán học tính độ tương đồng ngữ nghĩa Cosine Similarity cho RAG (Thành viên A).
/// Công thức: cos(A, B) = (A · B) / (||A|| * ||B||), giá trị từ -1 đến 1 (càng gần 1 càng giống nghĩa).
/// </summary>
public static class VectorMathHelper
{
    public static float[]? DeserializeVector(string? embeddingJson)
    {
        if (string.IsNullOrWhiteSpace(embeddingJson))
            return null;

        return JsonSerializer.Deserialize<float[]>(embeddingJson);
    }

    public static double CosineSimilarity(ReadOnlySpan<float> vectorA, ReadOnlySpan<float> vectorB)
    {
        if (vectorA.Length == 0 || vectorA.Length != vectorB.Length)
            return 0;

        double dotProduct = 0;
        double normA = 0;
        double normB = 0;

        for (int i = 0; i < vectorA.Length; i++)
        {
            dotProduct += vectorA[i] * vectorB[i];
            normA += vectorA[i] * vectorA[i];
            normB += vectorB[i] * vectorB[i];
        }

        double denominator = Math.Sqrt(normA) * Math.Sqrt(normB);
        return denominator == 0 ? 0 : dotProduct / denominator;
    }
}
