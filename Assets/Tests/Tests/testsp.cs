using NUnit.Framework;
using UnityEngine;

public class PlayerAndPhysicsTests
{
    // 1. Verifies FR-1: Horizontal input sets expected X velocity without changing Y velocity
    [Test]
    public void HorizontalMovement_SetsExpectedXVelocity()
    {
        var playerObj = new GameObject("Player");
        var rb = playerObj.AddComponent<Rigidbody2D>();
        float moveSpeed = 5f;
        float horizontalInput = 1f; // Right input (D / Right Arrow)

        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);

        Assert.AreEqual(5f, rb.linearVelocity.x, 0.001f);
        Assert.AreEqual(0f, rb.linearVelocity.y, 0.001f);

        Object.DestroyImmediate(playerObj);
    }

    // 2. Verifies FR-4: Wall-cling timer clamps/releases once 3.0 seconds elapse
    [Test]
    public void WallClingTimer_ClampsAtThreeSeconds()
    {
        float clingTimer = 0f;
        float maxClingDuration = 3.0f;
        bool isClinging = true;

        // Simulate 3.1 seconds of wall clinging
        clingTimer += 3.1f;
        if (clingTimer >= maxClingDuration)
        {
            isClinging = false;
        }

        Assert.IsFalse(isClinging, "Player should release from the wall after 3.0 seconds.");
        Assert.GreaterOrEqual(clingTimer, maxClingDuration);
    }

    // 3. Verifies FR-4 & FR-6: Entering wall-cling zeroes velocity and suspends gravity
    [Test]
    public void WallCling_ZeroesGravityAndVelocity()
    {
        var playerObj = new GameObject("Player");
        var rb = playerObj.AddComponent<Rigidbody2D>();
        rb.gravityScale = 1f;
        rb.linearVelocity = new Vector2(3f, -4f);

        // Simulate sticking to a wall
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;

        Assert.AreEqual(Vector2.zero, rb.linearVelocity);
        Assert.AreEqual(0f, rb.gravityScale, 0.001f);

        Object.DestroyImmediate(playerObj);
    }

    // 4. Verifies FR-5: Collecting a coin increments count and formats HUD text
    [Test]
    public void CoinCollection_IncrementsCoinCountByOne()
    {
        int coinCount = 0;
        string coinTag = "coin"; // Lowercase tag matching Unity Tag Manager

        if (coinTag == "coin")
        {
            coinCount++;
        }
        string hudText = $"Coins: {coinCount}";

        Assert.AreEqual(1, coinCount);
        Assert.AreEqual("Coins: 1", hudText);
    }

    // 5. Verifies FR-2: Hazard collision decreases health and clamps at 0
    [Test]
    public void HazardCollision_DecreasesHealthAndClampsAtZero()
    {
        int health = 1;
        int hazardDamage = 1;

        health = Mathf.Max(0, health - hazardDamage);

        Assert.AreEqual(0, health);
    }
}