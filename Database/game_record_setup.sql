-- =========================================================
-- 기억력 카드 맞추기 - 새 컴퓨터용 MySQL 초기 설정
--
-- 실행 위치 : MySQL Workbench
-- 실행 계정 : root 등 사용자/DB 생성 권한이 있는 관리자 계정
--
-- 이 스크립트는 빈 데이터베이스를 만듭니다.
-- 기존 게임 기록은 포함하지 않습니다.
-- =========================================================


-- 1. 게임 기록 데이터베이스 생성
CREATE DATABASE IF NOT EXISTS game_record
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_0900_ai_ci;


-- 2. C# 프로그램에서 접속할 MySQL 사용자 생성
-- recordsettings.json의 User ID 및 Password와 같아야 합니다.
-- 아래 CHANGE_THIS_PASSWORD를 새 컴퓨터에서 사용할 비밀번호로 변경하세요.
CREATE USER IF NOT EXISTS 'cardgame_app'@'localhost'
    IDENTIFIED BY 'CHANGE_THIS_PASSWORD';


-- 3. 게임 실행에 필요한 최소 권한 부여
-- SELECT : 순위 조회
-- INSERT : 새로운 기록 저장
-- UPDATE : 더 빠른 최고 기록으로 갱신
-- DELETE : 메뉴의 전체 기록 초기화
GRANT SELECT, INSERT, UPDATE, DELETE
    ON game_record.*
    TO 'cardgame_app'@'localhost';


-- 4. 이후 명령이 적용될 데이터베이스 선택
USE game_record;


-- 5. 게임 기록 테이블 생성
CREATE TABLE IF NOT EXISTS record
(
    id INT NOT NULL AUTO_INCREMENT,
    nickname VARCHAR(20) NOT NULL,
    difficulty VARCHAR(20) NOT NULL,
    playtime INT NOT NULL,
    played_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT pk_record
        PRIMARY KEY (id),

    -- 같은 닉네임이라도 난이도가 다르면 별개의 기록입니다.
    -- 같은 닉네임 + 같은 난이도 조합은 하나의 최고 기록만 저장합니다.
    -- C#의 ON DUPLICATE KEY UPDATE가 작동하려면 반드시 필요합니다.
    CONSTRAINT uq_record_nickname_difficulty
        UNIQUE (nickname, difficulty)
);


-- 6. 생성 결과 확인
SELECT
    'game_record 데이터베이스 설정 완료' AS result;

SHOW TABLES FROM game_record;

SELECT
    id,
    nickname,
    difficulty,
    playtime,
    played_at
FROM record
ORDER BY id;
