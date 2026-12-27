package com.example.multi.app;

import static org.junit.Assert.assertEquals;

import org.junit.Test;

public class OrdersTest {
  @Test
  public void total() {
    assertEquals(30, new Orders().total(10, 3));
  }

  @Test
  public void nothingOrdered() {
    assertEquals(0, new Orders().total(10, 0));
  }
}
