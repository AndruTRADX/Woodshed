# Tasks

## Add email confirmation

Any dork without a validated email, like, sending a code and validate it, can register in the app and use it as normal, which should not be a thing at all, I have to come up with a way to validate email addresses that fits nicely with the architecture.

I was thinking I could send an email with a code, and have that code be written in cache, with the supposed email and the code. Example `<email>:<verification_code>` and have that resource be written in cache for a limited period of time, but I think this also needs some sort of validation of how much we can store in that cache before we just get rid of it, to avoid some sort of attack where they just blow up the cache memory entirely

I'm sure there is a way to properly do this, I have to investigate on this one.

---

If there are no task to be done, just leave this default message :D.
