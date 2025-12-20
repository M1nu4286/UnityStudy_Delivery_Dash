네, 사용자님의 지시대로 오늘 하루의 모든 고민과 성장이 담긴 최종 리드미를 가장 꼼꼼하게 작성해 드리겠습니다.

이 리드미는 단순한 기능 나열이 아니라, 사용자님이 오늘 겪은 **'시행착오'**와 **'깨달음'**을 논리적으로 보여주는 성장형 포트폴리오가 될 것입니다. 아래 내용을 그대로 README.md에 복사해서 사용하세요.

🚚 Delivery Driver 2D
Unity 엔진의 핵심 메커니즘 이해와 상태 제어 기반의 로직 구현을 목표로 한 2D 프로젝트

📺 Preview
(여기에 게임 실행 화면 GIF나 스크린샷을 넣어주세요)

🛠 핵심 학습 및 기술적 통찰 (Key Insights)
이번 프로젝트를 진행하며 단순히 기능을 구현하는 것을 넘어, 유니티 엔진의 작동 원리와 효율적인 워크플로우에 대해 다음과 같은 점들을 깊이 있게 파악했습니다.

1. 엔진 제어 및 동기화 (Engine Workflow)
인스펙터 우선권의 법칙: [SerializeField] 사용 시 코드의 초기값보다 유니티 인스펙터 창의 설정값이 절대적인 우선권을 갖는다는 점을 파악했습니다. 스크립트 수정이 반영되지 않을 때 Reset 기능을 통해 에디터와 코드를 강제로 동기화시키는 워크플로우를 체득했습니다.

UI 앵커(Anchor)와 피벗(Pivot): 앵커 프리셋으로 화면 해상도 대응 기준점을 잡고, 피벗 수치를 직접 조절하여 오브젝트 내부 중심축을 설정하는 정교한 UI 배치 원리를 정립했습니다.

2. 물리 및 연출 시스템 (Physics & Cinemachine)
차원별 물리 엔진의 독립성: 2D 프로젝트에서는 반드시 **2D가 접미사로 붙은 함수(OnCollisionEnter2D, OnTriggerEnter2D)**를 호출해야 물리 이벤트가 정상 작동함을 명확히 인지했습니다.

시네머신의 동적 관성: 카메라가 대상을 미끄러지듯 따라가는 부드러운 연출의 핵심이 Position Composer의 Damping(감쇠) 설정에 있음을 파악하고, 이를 조절하여 사용자 경험(UX)을 개선했습니다.

3. 그래픽 및 최적화 (Optimization)
Pixel Art Optimization: 픽셀 아트 본연의 선명함을 유지하기 위해 Filter Mode: Point(no filter) 설정과 PPU(Pixels Per Unit) 조절의 상관관계를 학습하여 적용했습니다.

CompareTag 활용: 문자열 비교 연산의 가비지 컬렉션(GC) 발생을 최소화하기 위해 CompareTag를 사용하여 런타임 성능을 최적화했습니다.

💻 주요 기능 구현 코드
📦 배달 상태 및 파티클 제어 (Delivery.cs)
bool hasPackage 변수를 활용한 상태 관리.

GetComponent<ParticleSystem>()을 사용하여 수령 시 Play(), 완료 시 Stop()으로 시각적 피드백 제공.

C#

void OnTriggerEnter2D(Collider2D collision)
{
    // 패키지 수령 로직
    if (collision.CompareTag("Package") && !hasPackage)
    {
        hasPackage = true;
        GetComponent<ParticleSystem>().Play();
        Destroy(collision.gameObject, delay);
    }
    // 고객에게 배달 완료 로직
    if (collision.CompareTag("Customer") && hasPackage)
    {
        hasPackage = false;
        GetComponent<ParticleSystem>().Stop();
        Destroy(collision.gameObject);
    }
}
🏎️ 차량 조작 및 속도 제어 (Drive.cs)
Keyboard.current 기반의 최신 Input System 적용.

독립적인 if문 설계를 통한 동시 입력 처리.

C#

void Update()
{
    // 전진/후진과 회전 입력을 분리하여 부드러운 동시 조작 구현
    float steerAmount = steer * steerSpeed * Time.deltaTime;
    float moveAmount = move * currentSpeed * Time.deltaTime;
    
    transform.Rotate(0, 0, steerAmount);
    transform.Translate(0, moveAmount, 0);
}
🧠 기술적 트러블슈팅 기록 (Detailed Troubleshooting)
1. 조작 간섭 문제: 전진과 회전의 동시 입력 불가
현상: 전진(W) 중 회전(A/D) 키를 누르면 하나만 작동하여 대각선 이동이 불가능함.

원인: if-else if 구조로 인해 상단 조건이 참이면 하단 조작 루틴을 무시하는 논리적 오류 발견.

해결: 이동과 회전 로직을 각각 독립적인 if문으로 분리하여 매 프레임 모든 입력이 병렬적으로 처리되도록 수정.

2. 스크립트 수정 사항 미반영 (값 고정 현상)
현상: 스크립트에서 이동 속도를 수정해도 게임 내 반영되지 않음.

원인: [SerializeField]에 의해 인스펙터에 한 번 기록된 값은 코드의 초기값보다 우선시되는 엔진 매커니즘 때문.

해결: 컴포넌트의 'Reset' 기능을 활용하여 인스펙터 값을 스크립트의 최신 값으로 동기화함.

3. 2D 물리 이벤트 미감지 오류
현상: Collider2D가 부착되어 있음에도 충돌 이벤트가 발생하지 않음.

원인: 2D 물리 엔진(Box2D) 사용 시 3D용 함수(OnCollisionEnter)를 사용하여 엔진이 이벤트를 가로채지 못함.

해결: 함수명을 2D 접미사가 붙은 형태로 수정하여 물리 충돌 감지 정상화.