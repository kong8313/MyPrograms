## Description 🟩
Briefly describe the changes you've made.

## Checklist 🟨
- [ ] Added/updated tests for the changes (if applicable).
- [ ] Existing functionalities are unaffected (all existing tests pass).
- [ ] Added/updated interviewer activity events (if relevant).
- [ ] If changes modify specific tables, RabbitMQ message has been published via SqlTableUpdatedMessagePublisher to clear in-memory cache in the backend.
  - Affected Tables: BvBackendInstance, BvDialers, BvBreakType, BvCallCenter, BvInboundTelephoneNumber, BvPerson, BvPersonGroup, BvSchedule, BvScheduleParam, BvState, BvSurvey, BvTimezone, BvShift, BvShiftType, BvTimezoneShift, BvSystemSetting

## Before Merging 🟥
- [ ] Manual QA has been completed or is not required.
- [ ] Build for the master branch is green. [Check Build Status](https://teamcity.firmglobal.com/project/ConfirmitHorizonsApplicationsV190_ConfirmitCatiInterviewerApi?branch=%3Cdefault%3E&buildTypeTab=overview&mode=builds)


/assign me
/assign_reviewer @VyacheslavR @Evgenii.Leshin @DmitryS6 @egor.klimov
