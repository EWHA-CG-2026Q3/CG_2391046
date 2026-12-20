<div align="center">

# 🏮 비 그친 밤, 풍등이 오르는 절 마당

**돌 아치문을 지나 석등과 쌍탑 사이의 정자로 들어가면, 하늘 가득 풍등이 떠오른다.**

![Unity](https://img.shields.io/badge/Unity-6000.3.23f1-000000?logo=unity&logoColor=white)
![URP](https://img.shields.io/badge/Render-URP-4B6BFB)
![C#](https://img.shields.io/badge/C%23-Procedural_Mesh-239120?logo=csharp&logoColor=white)
![HLSL](https://img.shields.io/badge/HLSL-Custom_Shader-5C2D91)
![VFX Graph](https://img.shields.io/badge/VFX_Graph-Lantern_Swarm-E87A00)

컴퓨터그래픽스 2026 기말 프로젝트 · 김유림 (2391046)

<img src="Docs/final_scene.gif" width="100%" alt="기말 장면 영상">

<sub>카메라 경로 전체(1분 55초)를 8배 빠르게 줄인 영상</sub>

</div>

---

## 🌙 컨셉

중간 프로젝트 **「비 그친 밤, 풍등이 오르는 정자」**를 이어 받아, 정자를 절 마당의 중심 건물처럼 두고 **문 → 석등 → 탑 → 정자**를 한 축 위에 좌우 대칭으로 놓았다.

정자와 등은 **따뜻한 불빛**으로, 돌 구조물은 **차가운 달빛**으로 보이도록 셰이더와 색 보정을 나누어 맞췄다. 두 온도가 한 화면 안에서 맞부딪치는 것이 이 장면의 중심이다.

---

## 🎥 카메라가 지나가는 길

카메라는 아치문 밖에서 출발해 돌길을 따라 정자에 다가간 뒤, 높이 올라가 풍등 떼가 오르는 하늘과 정자를 함께 내려다본다.

<table>
<tr>
<td width="50%"><img src="Docs/final_arch.jpg" alt="아치문"></td>
<td width="50%"><img src="Docs/final_pavilion.jpg" alt="정자"></td>
</tr>
<tr>
<td align="center"><b>① 아치문</b><br><sub>코드로 쌓은 돌 블록 아치 너머로 석등 한 쌍과 정자가 보인다</sub></td>
<td align="center"><b>② 정자</b><br><sub>베지에 곡면 한지등이 투과 셰이더로 안에서부터 빛난다</sub></td>
</tr>
<tr>
<td width="50%"><img src="Docs/final_overview.jpg" alt="내려다본 모습"></td>
<td width="50%"><img src="Docs/final_sky.jpg" alt="풍등 떼"></td>
</tr>
<tr>
<td align="center"><b>③ 쌍탑 사이</b><br><sub>달빛 돌 셰이더로 석탑의 윤곽이 밤하늘에서도 살아난다</sub></td>
<td align="center"><b>④ 하늘</b><br><sub>VFX Graph로 만든 풍등 수백 개가 바람에 흔들리며 오른다</sub></td>
</tr>
</table>

---

## ✨ 대표 기법

| | 기법 | 한 줄 설명 | 파일 |
|:-:|---|---|---|
| 🏮 | **한지 투과 셰이더** | Blinn-Phong에 뒤에서 오는 빛의 투과와 안쪽 불빛을 더해, 한지등이 안에서 켜진 것처럼 보이게 했다 | `Final_HanjiLantern.shader` |
| 🌀 | **베지에 회전 곡면 한지등** | 3차 베지에 곡선 단면을 Y축 둘레로 돌려 둥근 등을 만들고, 법선을 곡선의 미분으로 직접 계산했다 | `Final_LanternSurface.cs` |
| 🎆 | **VFX 풍등 떼** | VFX Graph의 메시 출력으로 풍등 수백 개가 정자 뒤에서 흔들리며 하늘로 오르게 했다 | `VFX_Final_LanternSwarm.vfx` |

<details>
<summary><b>그 밖에 만든 것 펼쳐 보기</b></summary>

<br>

| 항목 | 내용 | 파일 |
|---|---|---|
| 코드 메시: 돌 아치문 | 반원을 블록으로 나누고 면마다 정점을 따로 둬 각진 돌 블록을 만듦 (Segments로 블록 수 조절) | `Final_StoneArchMesh.cs` |
| ProBuilder 메시: 석등 | Cube에서 Extrude를 반복해 받침, 기둥, 불 칸, 경사 지붕을 쌓음 | `StoneLantern` |
| 조명: 달빛 돌 셰이더 | Half Lambert와 두 색 보간, 달빛 쪽 림 빛 | `Final_MoonStone.shader` |
| 카메라 경로 | Spline 제어점 6개, 100초 동안 정자를 바라보며 이동 | `CameraPath`, `Final_CameraLookAt.cs` |
| 데칼: 돌길 | 아치문부터 정자 계단까지 6.5m 돌길 | `Decal_StonePath` |
| 포스트프로세싱 | Split Toning으로 밝은 곳은 따뜻하게, 어두운 곳은 차갑게 나눔 | `Final_Profile` |
| 쌍탑 | 층마다 줄어드는 탑을 코드로 생성 | `Final_StonePagodaMesh.cs` |

</details>

---

## 🔧 가장 오래 붙잡았던 문제

> **풍등이 하늘로 오르지 않았다.**

풍등이 생긴 자리 근처에서 맴돌기만 하고, 멀리 있는 것만 지평선에 작은 점으로 보였다. Set Velocity의 Y 값, 생성 범위와 크기, Prewarm 값을 차례로 확인했지만 모두 정상이었다.

원인은 Update 단계의 **Turbulence 블록이 Relative 모드**에 Drag 1로 되어 있던 것이었다. Relative 모드는 입자 속도를 난류 속도 쪽으로 끌어당기기 때문에, 위로 주었던 속도가 거의 지워졌다. **Absolute 모드**로 바꿔 원래 속도는 그대로 두고 바람 힘만 더해지게 하자 풍등이 하늘로 퍼져 올랐다.

---

## 🌧️ 중간 프로젝트: 비 그친 밤, 풍등이 오르는 정자

기말 장면의 바탕이 된 중간 프로젝트이다. 반복문으로 만든 **육각 풍등**이 **Matrix4x4** 변환으로 떠다니며 돌고 숨 쉬듯 크기가 바뀌고, 정자 바닥에는 가장자리가 출렁이는 **웅덩이 메시**를 두었다.

<table>
<tr>
<td width="50%"><img src="Docs/mid_lantern.jpg" alt="육각 풍등"></td>
<td width="50%"><img src="Docs/mid_puddle.jpg" alt="웅덩이"></td>
</tr>
<tr>
<td align="center"><b>육각 풍등</b><br><sub>반복문 메시 + Matrix4x4.TRS</sub></td>
<td align="center"><b>출렁이는 웅덩이</b><br><sub>주파수가 다른 sin 세 개로 만든 가장자리</sub></td>
</tr>
</table>

---

## ▶️ 실행 방법

1. Unity **6000.3.23f1**로 이 저장소를 엽니다.
2. `Assets/Final/Final_Landscape.unity` 장면을 엽니다.
3. **Play**를 누르면 카메라가 경로를 따라 약 100초 동안 움직입니다.
4. 재생 중 **L** 키로 항목 이름표를 켜고 끌 수 있습니다.

## 🛠️ 사용 기술

Unity 6 URP · C# · HLSL · Splines · ProBuilder · VFX Graph · URP Decal · Volume(포스트프로세싱) · Unity Recorder

## 📦 외부 에셋

| 에셋 | 출처 · 라이선스 | 쓰인 곳 |
|---|---|---|
| Rock058 | [ambientCG](https://ambientcg.com/view?id=Rock058) · CC0 | 돌 아치문 텍스처 (`Assets/ThirdParty/StoneArch`) |
| T_Stone | Pixabay (업로더 Farbsynthese) · Pixabay 콘텐츠 라이선스 | 돌길 데칼 (`Assets/ThirdParty/Textures`) |
