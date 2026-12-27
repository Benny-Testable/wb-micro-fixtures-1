package com.example.multi.core;

public class Pricing {
  private byte[] rates = {1, 2, 3};

  /** Planted: returns the internal array (SpotBugs EI_EXPOSE_REP, group MALICIOUS_CODE). */
  public byte[] getRates() {
    return rates;
  }

  /** Planted: weak hash (find-sec-bugs WEAK_MESSAGE_DIGEST_MD5, group SECURITY). */
  public byte[] fingerprint(byte[] input) throws java.security.NoSuchAlgorithmException {
    return java.security.MessageDigest.getInstance("MD5").digest(input);
  }

  public int discount(int amount, int percent) {
    if (percent < 0 || percent > 100) {
      throw new IllegalArgumentException("percent");
    }
    return amount - amount * percent / 100;
  }
}
