Shader "Custom/URP_Metaball_Fixed"
{
    Properties
    {
        _MainTex ("Source (Render Texture)", 2D) = "white" {}
        _Color ("Main Color", Color) = (1,1,1,1)
        _Cutoff ("Threshold", Range(0, 1)) = 0.5
        _Softness ("Edge Softness", Range(0, 0.1)) = 0.02
    }

    SubShader
    {
        Tags 
        { 
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent" 
            "Queue" = "Transparent" 
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            // 修正后的路径
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

            sampler2D _MainTex;
            float4 _Color;
            float _Cutoff;
            float _Softness;

            Varyings vert (Attributes input) {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

          half4 frag (Varyings input) : SV_Target {
    float4 texCol = tex2D(_MainTex, input.uv);
    
    // 关键修正逻辑：
    // 如果 alpha 很小但 rgb 还是黑色，说明受到了背景黑色的污染。
    // 我们尝试恢复原始 RGB（注意防止除以 0）
    if (texCol.a > 0.01) {
        texCol.rgb /= texCol.a;
    }

    float alpha = texCol.a;
    if (alpha < _Cutoff) discard;

    float finalAlpha = smoothstep(_Cutoff, _Cutoff + _Softness, alpha);

    // 输出时重新应用你想要的颜色，或者直接输出修正后的 texCol
    // 如果你保留原色：
    return half4(texCol.rgb, finalAlpha);
}
            ENDHLSL
        }
    }
}