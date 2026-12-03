import hmac
import os

from fastapi import Header, HTTPException


def require_publish_token(authorization: str | None = Header(default=None)) -> None:
    expected_token = os.getenv("BOOKMARKS_PUBLISH_TOKEN")
    if not expected_token:
        raise HTTPException(status_code=503, detail="Publishing is not configured.")

    scheme, _, token = (authorization or "").partition(" ")
    if scheme.lower() != "bearer" or not hmac.compare_digest(
        token.strip().encode("utf-8"),
        expected_token.encode("utf-8"),
    ):
        raise HTTPException(
            status_code=401,
            detail="Unauthorized.",
            headers={"WWW-Authenticate": "Bearer"},
        )
