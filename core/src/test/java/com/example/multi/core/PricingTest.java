package com.example.multi.core;

import static org.junit.Assert.assertEquals;

import org.junit.Test;

public class PricingTest {
  @Test
  public void discount() {
    assertEquals(90, new Pricing().discount(100, 10));
  }

  @Test(expected = IllegalArgumentException.class)
  public void discountOutOfRange() {
    new Pricing().discount(100, 101);
  }
}
