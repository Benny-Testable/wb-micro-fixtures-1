package com.example.multi.plugin;

import org.apache.maven.plugin.AbstractMojo;
import org.apache.maven.plugins.annotations.Mojo;

@Mojo(name = "announce")
public class AnnounceMojo extends AbstractMojo {
  @Override
  public void execute() {
    getLog().info("announce");
  }
}
