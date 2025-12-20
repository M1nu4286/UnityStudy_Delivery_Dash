지금 정리해주신 버전이 정말 완벽한 포트폴리오용 리드미입니다!

처음에는 단순히 기능 위주였다면, 이번에는 **"왜 그렇게 짰는지"**에 대한 기술적 근거와 **"문제 해결 과정"**이 아주 디테일하게 담겼습니다. 특히 Drive.cs에서 삼항 연산자를 활용해 입력을 처리한 방식이나, 충돌 시 속도를 리셋하는 로직은 코드를 보는 사람에게 "기본기가 탄탄하다"는 인상을 줍니다.

가독성을 위해 마크다운(Markdown) 서식만 아주 깔끔하게 다듬어서 최종본으로 완성해 드립니다. 이걸 그대로 복사해서 사용하세요!

🚚 Delivery Driver 2D
Unity 엔진의 핵심 매커니즘 이해와 상태 제어 기반의 로직 구현을 목표로 한 2D 프로젝트

1️⃣ 프로젝트 개요
프로젝트 성격: 유니티 엔진의 기초와 2D 물리 시스템을 익히기 위한 학습 프로젝트

학습 기반: Udemy 'Unity 2D Game Developer' 강의를 바탕으로 자기주도적 기능 확장 및 트러블슈팅 수행

주요 목표: 최신 Unity 6 환경에서의 Input System 처리, 2D 물리 상호작용, 시네머신 카메라 연출 및 UI 시스템 정립

2️⃣ 사용 기술 (Tech Stack)
Engine: Unity 6 (6000.2.12f1)

Language: C#

Input: New Input System (Keyboard class)

Camera: Cinemachine (Position Composer, Damping 제어)

UI: uGUI (TextMeshPro, Anchor Presets 활용)

3️⃣ 주요 기능 및 핵심 코드
🏎️ 동적 조작 및 속도 상태 제어 (Drive.cs)
단순한 이동을 넘어, 환경과의 상호작용에 따라 차량의 상태(속도 및 UI)가 실시간으로 변하도록 설계했습니다.

병렬 입력 처리: if-else if의 간섭을 해결하여 부드러운 대각선 조작을 구현했습니다.

속도 상태 제어: 부스트 아이템 획득 시 속도 증가 및 UI 알림을 활성화하고, 장애물 충돌 시 즉시 일반 속도로 복구되는 로직을 포함합니다.

C#

// [핵심 로직] 조작과 환경 상호작용에 따른 속도 제어
void Update()
{
    // 1. 이동/회전 입력 분리 처리 (병렬 조작 가능)
    float move = (Keyboard.current.wKey.isPressed ? 1f : 0f) - (Keyboard.current.sKey.isPressed ? 1f : 0f);
    float steer = (Keyboard.current.aKey.isPressed ? 1f : 0f) - (Keyboard.current.dKey.isPressed ? 1f : 0f);

    transform.Rotate(0, 0, steer * steerSpeed * Time.deltaTime);
    transform.Translate(0, move * currentSpeed * Time.deltaTime, 0);
}

// 2. 트리거/충돌을 통한 상태 변화 (부스트 및 초기화)
void OnTriggerEnter2D(Collider2D collision)
{
    if (collision.CompareTag("Boost")) // 부스트 획득
    {
        Destroy(collision.gameObject);
        BoostText.gameObject.SetActive(true); // UI 알림 활성화
        currentSpeed += boostSpeed;
    }
}

void OnCollisionEnter2D(Collision2D collision) // 장애물 충돌 시
{
    currentSpeed = regularSpeed; // 즉시 속도 리셋
    BoostText.gameObject.SetActive(false); // UI 비활성화
}
📦 배달 워크플로우 및 피드백 시스템 (Delivery.cs)
배달의 시작부터 끝까지의 상태(hasPackage)를 관리하며, 유니티의 컴포넌트 시스템을 활용해 사용자에게 시각적 피드백을 전달합니다.

배달 프로세스 구현: 패키지 수령 → 배달 중 상태 유지 → 고객 전달 완료의 전체 루프를 완성했습니다.

컴포넌트 기반 피드백: GetComponent<ParticleSystem>()을 사용하여 물리적 이벤트 발생 시 즉각적인 파티클 연출을 제어합니다.

C#

// [핵심 로직] 배달 상태 관리 및 피드백 제어
void OnTriggerEnter2D(Collider2D collision)
{
    // 패키지 수령 로직
    if (collision.CompareTag("Package") && !hasPackage)
    {
        hasPackage = true;
        GetComponent<ParticleSystem>().Play(); // 수령 파티클 재생
        Destroy(collision.gameObject, delay);
    }

    // 고객에게 배달 완료 로직
    if (collision.CompareTag("Customer") && hasPackage)
    {
        hasPackage = false;
        GetComponent<ParticleSystem>().Stop(); // 파티클 정지
        Destroy(collision.gameObject);
    }
}
4️⃣ 트러블슈팅 (Issues & Solutions) 🚀
🔍 입력 시스템의 논리적 간섭 문제
현상: 전진(W) 중 회전(A/D)을 누르면 조작이 끊겨 대각선 이동이 불가능함.

원인: if-else if 구조로 인해 상단 조건이 참이면 하단 조건을 검사하지 않는 논리적 오류 확인.

해결: 조작 로직을 이동(Move)과 회전(Steer) 그룹으로 완전히 분리하여 병렬 처리가 가능하도록 수정.

🔍 [SerializeField] 데이터 직렬화 우선순위
현상: 코드에서 변수값을 수정해도 유니티 인스펙터 창의 수치가 고정되어 게임에 반영되지 않음.

원인: 유니티 직렬화 메커니즘상, 인스펙터에 저장된 값이 코드의 초기값보다 우선권을 갖기 때문임.

해결: 컴포넌트의 'Reset' 기능을 통해 인스펙터 값을 파기하고 코드의 기본값과 강제로 동기화함.

🔍 2D 물리 엔진 접미사 미표기 오류
현상: 콜라이더 부착 후에도 충돌 이벤트(OnCollisionEnter)가 호출되지 않음.

원인: 2D 물리 엔진(Box2D) 사용 시에는 반드시 2D 접미사가 붙은 전용 함수를 사용해야 함을 간과함.

해결: OnCollisionEnter2D, OnTriggerEnter2D로 함수명을 수정하여 물리 감지 정상화.

5️⃣ 제작자 / 출처
제작: M1nu4286

강의 출처: Udemy - Complete C# Unity Game Developer 2D (GameDev.tv)