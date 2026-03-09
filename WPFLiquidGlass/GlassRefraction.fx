sampler2D input : register(s0); // 背景采样器

//--- 从 WPF 传入的参数 (使用 C4-C7 寄存器防止冲突) ---

// Border 的实际尺寸 (Width, Height)
float2 BorderSize : register(c4);
// Border 的圆角半径 (CornerRadius)
float CornerRadius : register(c5);
// 折射和高光影响的物理宽度 (像素)
float EffectWidth : register(c6);
// 折射强度 (0.01 - 0.05)
float RefractionPower : register(c7);

//----------------------------------------------------------
// 通用 2D 圆角矩形有向距离函数 (SDF)
// p: 当前像素坐标 (相对于矩形中心)
// b: 矩形的半尺寸 (Width/2, Height/2)
// r: 圆角半径
// 返回值: <0 在内部, =0 在边缘, >0 在外部
//----------------------------------------------------------
float sdRoundRect(float2 p, float2 b, float r)
{
    float2 d = abs(p) - (b - r);
    return min(max(d.x, d.y), 0.0) + length(max(d, 0.0)) - r;
}

float4 main(float2 uv : TEXCOORD) : COLOR
{
    float2 pixelPos = (uv - 0.5) * BorderSize;
    float2 halfSize = BorderSize * 0.5;
    float distance = sdRoundRect(pixelPos, halfSize, CornerRadius);

    // 1. 获取边缘因子和法线方向
    float edgeFactor = smoothstep(-EffectWidth, 0.0, distance);
    float2 normal = normalize(-pixelPos);

    // 2. 定义色散强度 (可以根据需要调整这个系数)
    // 强度随 edgeFactor 增加，即越靠近边缘色散越明显
    float dispersion = 0.015 * edgeFactor;

    // 3. 分色采样 (核心色散逻辑)
    // 为红、绿、蓝通道计算不同的 UV 偏移
    float2 uvR = uv + normal * (RefractionPower + dispersion) * edgeFactor;
    float2 uvG = uv + normal * (RefractionPower) * edgeFactor;
    float2 uvB = uv + normal * (RefractionPower - dispersion) * edgeFactor;

    // 分别采样背景
    float r = tex2D(input, uvR).r;
    float g = tex2D(input, uvG).g;
    float b = tex2D(input, uvB).b;
    float a = tex2D(input, uvG).a; // 使用绿色通道的 Alpha

    // 4. 合成最终颜色
    // 依然不加任何 +specular，确保不会产生白边
    return float4(r, g, b, a);
}