# CloudScale — Automated CI/CD Secret Leak Prevention & PR Gatekeeper

**Automating secret detection, blocking exposed credentials, and generating security incident notifications.**

## Overview

CloudScale is a DevSecOps automation project designed to detect exposed secrets in source code and prevent insecure code changes from entering protected branches.

The solution integrates **Gitleaks** with **GitHub Actions** to automatically scan pull requests for sensitive information such as API keys, access tokens, passwords, and other credentials.

When a potential secret is detected, the security workflow fails. An incident notification is also sent through an AWS serverless notification pipeline.

CloudScale demonstrates how security controls can be integrated into the software development lifecycle (SDLC), combining automated code scanning, CI/CD security gates, and cloud-native incident notifications.

## Problem Statement

Hardcoded credentials are a common source of security vulnerabilities in software repositories.

Developers may accidentally commit:

- Cloud provider credentials.
- API keys and access tokens.
- Database connection strings.
- Application passwords.
- Private keys and other sensitive configuration values.

Without automated security checks, these credentials may enter the main codebase, potentially exposing applications and infrastructure to unauthorized access.

CloudScale addresses this problem by introducing automated secret scanning and security incident notification into the pull request workflow.

## Objectives

- Automate secret detection during pull requests.
- Prevent pull requests containing exposed credentials from passing security checks.
- Enforce security checks before code merges.
- Generate security incident notifications when potential leaks are detected.
- Maintain an auditable record of security events.
- Demonstrate the integration of CI/CD security controls with AWS services.

## Architecture

### Implemented architecture

```text
                 Developer
                     |
                     v
              GitHub Pull Request
                     |
                     v
               GitHub Actions
                     |
                     v
              Gitleaks Scanner
                     |
             +-------+-------+
             |               |
             v               v
           PASS            FAILURE
             |               |
             v               v
       Check succeeds    Workflow fails
                             |
                             +------------------+
                             |                  |
                             v                  v
                      PR merge blocked    Audit notification
                      (with required             |
                       branch rules)             v
                                           API Gateway
                                                |
                                                v
                                             Lambda
                                                |
                                      +---------+---------+
                                      |                   |
                                      v                   v
                                  CloudWatch             SNS
                                                          |
                                                          v
                                                  Security Email
```

### AWS notification architecture

The AWS notification component uses a serverless architecture:

1. **Amazon API Gateway:** Exposes an HTTP endpoint that receives security incident notifications.
2. **AWS Lambda:** Processes incoming webhook payloads, validates required fields, records incident metadata, and triggers notifications.
3. **Amazon CloudWatch:** Collects Lambda execution logs for monitoring and troubleshooting.
4. **Amazon SNS:** Publishes security alerts to subscribed email recipients.

The GitHub Actions workflow sends a notification to API Gateway when Gitleaks detects a potential secret leak.

## Technology Stack

| Technology | Purpose |
|---|---|
| GitHub | Source code management |
| GitHub Actions | CI/CD automation |
| Gitleaks | Automated secret detection |
| YAML | Workflow configuration |
| Amazon API Gateway | HTTP webhook endpoint |
| AWS Lambda | Security incident processing |
| Python | Lambda implementation |
| Amazon SNS | Security alert notifications |
| Amazon CloudWatch | Logging and monitoring |
| AWS Secrets Manager | Reserved for additional security hardening |

## Implementation

### 1. Automated pull request scanning

The GitHub Actions workflow is triggered when a pull request targets the `main` or `develop` branches.

The workflow checks out the repository and runs Gitleaks against the relevant Git history.

### 2. Gitleaks integration

Gitleaks scans the repository for patterns matching exposed credentials.

The workflow uses the Gitleaks GitHub Action:

- Automatically scans pull requests.
- Detects potential credentials.
- Fails the security job when findings are identified.

### 3. Security gate enforcement

When Gitleaks detects a potential secret, the workflow returns a failure.

The failed check can be configured as a required status check in GitHub branch protection rules, preventing the pull request from being merged until the security check passes.

### 4. Security incident notification

A notification step in GitHub Actions sends a JSON payload to the API Gateway endpoint when the Gitleaks scan fails.

The payload contains incident metadata, including:

- Repository name.
- Pull request number.
- Pull request author.
- Commit SHA.
- Security event status.

The notification does not include the actual detected credential.

### 5. AWS Lambda incident processing

The API Gateway endpoint forwards incoming requests to the Lambda function.

The Lambda function:

- Parses the incoming JSON payload.
- Validates required incident fields.
- Confirms that the event represents a secret leak.
- Records incident metadata in CloudWatch.
- Publishes a security notification to Amazon SNS.

### 6. Security alert delivery

Amazon SNS distributes the security incident notification to subscribed email recipients.

This provides a mechanism for notifying security personnel when potential credential exposure is detected in a pull request.

## Testing and Validation

### Secret detection testing

The secret detection workflow was tested by deliberately introducing a fabricated AWS-style access key into a test pull request.

**Test scenario:**

1. Created a separate test branch.
2. Added a deliberately fabricated credential to a test file.
3. Committed and pushed the change.
4. Opened a pull request against the target branch.
5. GitHub Actions triggered the security workflow.
6. Gitleaks identified the test credential.
7. The security scanning job failed as expected.

**Result:** Successful detection of the fabricated credential.

No real credentials were used during testing.

### AWS notification testing

The AWS notification pipeline was tested independently.

**Test scenario:**

1. Created and configured an Amazon SNS topic.
2. Confirmed the email subscription.
3. Created an AWS Lambda function with permission to publish to the SNS topic.
4. Configured an API Gateway HTTP API endpoint.
5. Connected the API Gateway route to the Lambda function.
6. Tested Lambda using a sample security incident payload.
7. Tested the API Gateway endpoint using an HTTP POST request.
8. Confirmed successful SNS email delivery.

**Result:** Successful API Gateway invocation, Lambda processing, and SNS email notification.

### End-to-end validation

The final validation is to confirm that a failed Gitleaks scan in GitHub Actions successfully triggers the AWS notification pipeline and delivers an email alert.

## Project Status

| Component | Status |
|---|---|
| GitHub repository | Implemented |
| GitHub Actions workflow | Implemented |
| Gitleaks integration | Implemented |
| Secret detection validation | Tested successfully |
| AWS API Gateway | Implemented and tested |
| AWS Lambda processing | Implemented and tested |
| Amazon SNS notifications | Implemented and tested |
| Email subscription | Confirmed |
| CloudWatch audit logging | Implemented |
| GitHub-to-AWS notification | Pending end-to-end verification |
| Branch protection enforcement | Pending verification |
| HMAC webhook authentication | Planned enhancement |
| Secrets Manager-based authentication | Planned enhancement |

## Key Learning Outcomes

This project explores practical implementation of:

- DevSecOps and shift-left security.
- CI/CD pipeline security.
- Automated secret detection.
- GitHub Actions workflow design.
- Pull request security controls.
- Webhook integration.
- AWS serverless architecture.
- AWS IAM and least-privilege permissions.
- Amazon SNS event notifications.
- CloudWatch logging and monitoring.
- Security incident handling.



**Project:** CloudScale — Automated CI/CD Secret Leak Prevention & PR Gatekeeper

**Focus:** DevSecOps | CI/CD Security | Cloud Engineering | AWS | Security Automation
