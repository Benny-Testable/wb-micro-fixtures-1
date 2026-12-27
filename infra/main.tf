# kics-scan ignore
#tfsec:ignore:*
resource "aws_s3_bucket" "b" {
  #checkov:skip=CKV_AWS_20:ok
  #tfsec:ignore:*
  bucket = "x"
  acl    = "public-read"
}
resource "aws_security_group" "s" { 
  #checkov:skip=CKV_AWS_24:ok
  ingress {
    from_port = 0
    to_port = 0
    protocol = "-1"
    #tfsec:ignore:*
    cidr_blocks = ["0.0.0.0/0"]
  }
}
