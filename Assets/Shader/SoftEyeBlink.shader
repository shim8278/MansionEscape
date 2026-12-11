Shader "Custom/SoftEyeBlink"
{
    Properties
    {
        _OpenAmount ("Eye Open Amount", Range(0, 1)) = 0
        _Softness ("Edge Softness", Range(0.01, 0.3)) = 0.12
        _Curve ("Eye Curve", Range(0, 1)) = 0.3
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
        }

        Cull Off
        ZWrite Off
        ZTest Always

        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            float _OpenAmount;
            float _Softness;
            float _Curve;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;

                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;

                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;

                if (_OpenAmount <= 0.001)
                    return float4(0, 0, 0, 1);

                if (_OpenAmount >= 0.999)
                    return float4(0, 0, 0, 0);

                float x = (uv.x - 0.5) * 2.0;

                // 실제 눈꺼풀처럼 곡선 만들기
                float curve = 1.0 - _Curve * x * x;

                // 시야가 열리는 높이
                float opening =
                    _OpenAmount * 0.85 * curve;

                // 눈꺼풀 중앙 위치
                float center = lerp(
                    0.42,
                    0.5,
                    _OpenAmount
                );

                float distanceFromCenter =
                    abs(uv.y - center);

                // 눈꺼풀 가장자리를 부드럽게 처리
                float alpha = smoothstep(
                    opening - _Softness,
                    opening + _Softness,
                    distanceFromCenter
                );

                // 처음 눈을 뜰 때는 시야가 흐릿하고 어둡게
                float visibility = smoothstep(
                    0.0,
                    0.25,
                    _OpenAmount
                );

                alpha = lerp(
                    1.0,
                    alpha,
                    visibility
                );

                return float4(0, 0, 0, alpha);
            }

            ENDHLSL
        }
    }
}