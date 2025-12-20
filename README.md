🚚 Delivery Driver 2D
Unity 엔진의 핵심 메커니즘 이해와 상태 제어 기반의 로직 구현을 목표로 한 2D 프로젝트

🛠 핵심 학습 및 기술적 통찰 (Key Insights)
이번 프로젝트를 진행하며 단순히 기능을 구현하는 것을 넘어, 유니티 엔진의 작동 원리와 효율적인 워크플로우에 대해 다음과 같은 점들을 깨닫고 적용했습니다.

1. 엔진 제어 및 동기화 (Engine Workflow)
인스펙터 우선권의 법칙: [SerializeField] 사용 시 코드의 초기값보다 유니티 인스펙터 창의 설정값이 절대적인 우선권을 갖는다는 점을 파악했습니다. 값이 동기화되지 않을 때 Reset 기능을 통해 스크립트와 에디터를 일치시키는 효율적인 관리법을 익혔습니다.

UI 앵커(Anchor)와 피벗(Pivot): 앵커 프리셋으로 화면의 기준 위치를 잡고, 피벗 수치를 직접 조절하여 다양한 해상도 환경에서도 깨지지 않는 정교한 레이아웃 배치 원리를 터득했습니다.

2. 물리 및 연출 시스템 (Physics & Cinemachine)
차원별 물리 엔진의 독립성: 2D 프로젝트에서는 반드시 **2D가 접미사로 붙은 함수(OnCollisionEnter2D, OnTriggerEnter2D)**를 호출해야 물리 이벤트가 발생한다는 점을 명확히 인지했습니다.

시네머신의 동적 관성: 카메라가 대상을 추적할 때 발생하는 부드러운 시간차의 정체가 Position Composer의 Damping(감쇠) 설정에 있음을 파악하고, 이를 조절하여 자연스러운 카메라 연출을 구현했습니다.

3. 그래픽 최적화 (Graphics Optimization)
Pixel Art Optimization: 픽셀 아트의 선명도를 유지하기 위해 Filter Mode: Point(no filter) 설정과 PPU(Pixels Per Unit) 조절의 상관관계를 학습하여 적용했습니다.

💻 주요 기능 구현 코드
📦 배달 상태 및 파티클 제어 (Delivery.cs)
bool hasPackage 변수를 활용한 배달 상태 관리 및 CompareTag 최적화.

GetComponent<ParticleSystem>()을 통한 아이템 수령/완료 시 시각 효과 동적 제어.

C#

void OnTriggerEnter2D(Collider2D collision)
{
    if (collision.CompareTag("Package") && !hasPackage)
    {
        hasPackage = true;
        GetComponent<ParticleSystem>().Play();
        Destroy(collision.gameObject, delay);
    }
    if (collision.CompareTag("Customer") && hasPackage)
    {
        hasPackage = false;
        GetComponent<ParticleSystem>().Stop();
        Destroy(collision.gameObject);
    }
}
🏎️ 차량 조작 및 부스트 (Drive.cs)
전진/후진과 회전 입력을 독립적으로 처리하여 동시 조작이 가능한 핸들링 구현.

트리거 시 속도 증가 및 물리 충돌 시 속도 초기화 패널티 로직 적용.

🧠 기술적 트러블슈팅 기록 (Detailed Troubleshooting)
1. 전진과 회전 입력 간의 간섭 문제
현상: 차량 조작 시 전진 키(W)와 회전 키(A/D)를 동시에 누르면 한 방향의 입력만 처리됨.

원인: 입력 로직을 if-else if 구조로 작성하여, 상단 조건이 참일 경우 하단 루틴을 건너뛰는 논리적 오류 발견.

해결: 전진/후진과 회전 로직을 각각 독립적인 if문 블록으로 분리하여 동시 조작감 구현.

2. 스크립트 수정 사항 미반영 문제
현상: C# 스크립트에서 변수 초기값을 수정했음에도 에디터상 실제 수치가 변하지 않음.

원인: [SerializeField] 사용 시 인스펙터 값이 코드 값보다 우선권을 갖는 매커니즘 파악.

해결: 컴포넌트의 'Reset' 기능을 실행하여 인스펙터 값을 스크립트 설정값으로 강제 동기화하여 해결.

3. 물리 이벤트 미발생 오류
현상: Collider2D 부착 후에도 OnCollisionEnter 함수가 호출되지 않음.

원인: 2D 물리 엔진(Box2D) 사용 시에는 반드시 함수명 뒤에 2D 접미사가 붙어야 함을 망각함.

해결: 함수명을 OnCollisionEnter2D로 수정하여 물리 충돌 감지 정상화.