resource "aws_s3_bucket" "b" {
  bucket = "x"
  acl    = "public-read"
}
resource "aws_security_group" "s" {
  ingress {
    from_port = 0
    to_port = 0
    protocol = "-1"
    cidr_blocks = ["0.0.0.0/0"]
  }
}
