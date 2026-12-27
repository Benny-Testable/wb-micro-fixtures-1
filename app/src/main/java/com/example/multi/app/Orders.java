package com.example.multi.app;

public class Orders {
  private byte[] receipt = {4, 5};

  /** Planted: returns the internal array (SpotBugs EI_EXPOSE_REP, group MALICIOUS_CODE). */
  public byte[] getReceipt() {
    return receipt;
  }

  /** Planted: path from a parameter (find-sec-bugs PATH_TRAVERSAL_IN, group SECURITY). */
  public java.io.File open(String name) {
    return new java.io.File("/srv/orders/" + name);
  }

  /** Planted: command from a parameter (find-sec-bugs COMMAND_INJECTION, group SECURITY). */
  public int export(String command) throws java.io.IOException {
    Runtime.getRuntime().exec(command);
    return 1;
  }

  public int total(int unitPrice, int quantity) {
    if (quantity <= 0) {
      return 0;
    }
    return unitPrice * quantity;
  }
}
