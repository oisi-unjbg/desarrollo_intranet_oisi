app.controller('ScheduleController', function (readParameters, $scope, $http) {

    $scope.SectionId = readParameters.get("s");
    $scope.Date = new Date();
    $scope.isSignedIn = false;
    $scope.unsyncevents = "";
    $scope.newEvent = {};
    $scope.calendarevent = {};
    $scope.submitting = false;
    $scope.CalendarId = "";
    $scope.isAdding = false;

    if ($scope.SectionId === '' || $scope.SectionId === null) {
        $scope.NoSection = true;
    }
    else {
        $scope.NoSection = false;
    }

    $scope.handleAuthClick = function () {
        $scope.isSignedIn = gapi.auth2.getAuthInstance().isSignedIn.get();
        $scope.checkSigninStatus($scope.isSignedIn);
    };

    $scope.handleSignoutClick = function () {
        gapi.auth2.getAuthInstance().signOut();
    };

    $scope.showUnsyncEvents = function (events) {
        $http.post("/web/calendar/google/event/check", JSON.stringify(events)).then(function (result) {
            if (result.data.length > 0) {
                $scope.unsyncevents = result.data.length;
            }
            else
                $scope.unsyncevents = "0";
            return result.data;
        }).catch(function (result) {
            return [];
        });
    };

    $scope.checkUpcomingEvents = function (events) {
        $http.post("/web/calendar/google/event/check", JSON.stringify(events)).then(function (result) {
            if (result.data.length > 0) {
                $scope.confirmUpcomingEvents(result.data);
            }
            return result.data;
        }).catch(function (result) {
            return [];
        });
    };

    $scope.confirmUpcomingEvents = function (events) {
        $scope.events = events;
        $scope.showEventsToConfirmModel();
    };

    $scope.addSelectedEvents = function () {
        $scope.selectedEvents = [];
        angular.forEach($scope.events, function (value, key) {
            if (value.selected === true) {
                $scope.selectedEvents.push(value);
            }
        });

        if ($scope.selectedEvents.length < 1) {
            $scope.selectedEvents = null;
        }
    };

    $scope.setLangCalendar = function (currentCultureName) {

        $scope.lang;

        switch (currentCultureName) {
            case "es":
                $scope.lang = "es";
                break;
            case "pt":
                $scope.lang = "pt-br";
                break;
            case "en":
                $scope.lang = "en";
                break;
            default:
                $scope.lang = null;
        }
    };

    $scope.submit = function () {

        $scope.addSelectedEvents();

        $http.post("/web/calendar/google/event/save", {
            'events': $scope.selectedEvents,
            'sectionId': $scope.SectionId
        }).then(function (result) {
            $("#SynchronizeEventsModal").hide();
            swal({
                title: result.data.title,
                text: result.data.message,
                type: "success",
                showCancelButton: false,
                confirmButtonColor: "#66BB6A",
                confirmButtonText: "Ok",
                cancelButtonText: result.data.cancel,
                closeOnConfirm: false
            }, function () {
                location.reload();
            });
        }).catch(function (result) {
            return [];
        });
    };

    $scope.submitEvent = function () {
        $scope.submitting = true;

        if ($scope.CalendarForm.$valid) {
            $scope.submitCalendarEvent();
        }
        else {
            $scope.submitted = true;
            $scope.submitting = false;
        }
    };

    $scope.submitCalendarEvent = function () {
        $('#CalendarForm').submit(function (e) {
            var formData = new FormData(this);

            $http.post("/web/calendar/save", formData, {
                withCredentials: true,
                headers: { 'Content-Type': undefined },
                transformRequest: angular.identity
            }).then(function (result) {
                swal({
                    title: result.data.title,
                    text: result.data.message,
                    type: "success",
                    showCancelButton: false,
                    confirmButtonColor: "#66BB6A",
                    confirmButtonText: "Ok",
                    closeOnConfirm: false
                }, function () {
                    location.reload();
                });
            }).catch(function (result) {
                $scope.submitted = true;
                $scope.submitting = false;
                swal({
                    title: result.data.title,
                    text: result.data.body,
                    type: "error",
                    showCancelButton: false,
                    confirmButtonColor: "#EF5350",
                    confirmButtonText: "Ok",
                    closeOnConfirm: true
                });
            });
        });
        $('#CalendarForm').submit();
    };

    $http.get("/web/calendar/list/fulldetail", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.ListDates = result.data;
        var eventos = $scope.ListDates;
        if ($scope.SectionId === '' || $scope.SectionId === null) {
            $('.lr-calendar').fullCalendar({
                aspectRatio: 2,
                lang: $scope.lang,
                height: 450,
                header: {
                    left: 'prev, next',
                    center: 'title',
                    right: 'month, agendaWeek, agendaDay'
                },
                buttonIcons: {
                    prev: 'none fa fa-arrow-left',
                    next: 'none fa fa-arrow-right',
                    prevYear: 'none fa fa-arrow-left',
                    nextYear: 'none fa fa-arrow-right'
                },
                editable: false,
                eventLimit: true, // allow "more" link when too many events
                viewRender: function (view, element) {
                    if (!cleanUI.hasTouch) {
                        $('.fc-scroller').jScrollPane({
                            autoReinitialise: true,
                            autoReinitialiseDelay: 100
                        });
                    }
                },
                defaultDate: $scope.Date,
                events: eventos,
                eventClick: function (calEvent, jsEvent, view) {
                    var id = calEvent.id;
                    $.ajax({
                        url: "/web/calendar/date/detail",
                        type: "POST",
                        data: { cl: id },
                        then: function (data) {
                            if (data.hangoutLink !== null) {
                                $scope.hasHangout = true;
                                $("#HangoutLink").attr("href", data.hangoutLink);
                            }
                            else {
                                $scope.hasHangout = false;
                            }
                            $scope.submitted = false;
                            $scope.submitting = false;
                            $scope.isAdding = false;
                            $scope.CalendarId = id;
                            $scope.calendarevent.Url = data.url;
                            $scope.calendarevent.CalendarId = id;
                            $scope.calendarevent.Title = data.title;
                            $scope.calendarevent.Author = data.author;
                            $scope.calendarevent.DateEnd = data.dateend;
                            $scope.calendarevent.isOwner = data.isOwner;
                            $scope.calendarevent.DateBegin = data.datebegin;
                            $scope.calendarevent.SyncWGoogle = false;
                            $("#CalendarModal").modal();
                            $scope.$apply();
                        },
                        catch: function () {
                        }
                    });

                }
            });

        }

        else {
            $('.lr-calendar').fullCalendar({
                aspectRatio: 2,
                lang: $scope.lang,
                height: 450,
                header: {
                    left: 'prev, next',
                    center: 'title',
                    right: 'month, agendaWeek, agendaDay'
                },
                buttonIcons: {
                    prev: 'none fa fa-arrow-left',
                    next: 'none fa fa-arrow-right',
                    prevYear: 'none fa fa-arrow-left',
                    nextYear: 'none fa fa-arrow-right'
                },
                editable: false,
                eventLimit: true, // allow "more" link when too many events
                viewRender: function (view, element) {
                    if (!cleanUI.hasTouch) {
                        $('.fc-scroller').jScrollPane({
                            autoReinitialise: true,
                            autoReinitialiseDelay: 100
                        });
                    }
                },
                defaultDate: $scope.Date,
                events: eventos,
                eventClick: function (calEvent, jsEvent, view) {
                    var id = calEvent.id;
                    $.ajax({
                        url: "/web/calendar/date/detail",
                        type: "POST",
                        data: { cl: id },
                        then: function (data) {
                            if (data.data.hangoutLink !== null) {
                                $scope.hasHangout = true;
                                $("#HangoutLink").attr("href", data.data.hangoutLink);
                            }
                            else {
                                $scope.hasHangout = false;
                            }
                            $scope.submitted = false;
                            $scope.submitting = false;
                            $scope.isAdding = false;

                            $scope.CalendarId = id;
                            $scope.calendarevent.Url = data.data.url;
                            $scope.calendarevent.CalendarId = id;
                            $scope.calendarevent.Title = data.data.title;
                            $scope.calendarevent.Author = data.data.author;
                            $scope.calendarevent.DateEnd = data.data.dateend;
                            $scope.calendarevent.isOwner = data.data.isOwner;
                            $scope.calendarevent.DateBegin = data.data.datebegin;
                            $scope.calendarevent.SyncWGoogle = false;
                            $("#CalendarModal").modal();
                            $scope.$apply();
                        },
                        catch: function () {
                        }
                    });

                }
            });
        }
    }).catch(function (result) {
        $scope.ListDates = [];
    });

    $scope.toggleAll = function () {
        var toggleStatus = $scope.isAllSelected;
        angular.forEach($scope.events, function (itm) { itm.selected = toggleStatus; });
    };

    $scope.optionToggled = function () {
        $scope.addSelectedEvents();
        $scope.isAllSelected = $scope.events.every(function (itm) { return itm.selected; });
    };

    $scope.showEventsToConfirmModel = function () {
        $("#SynchronizeEventsModal").modal();
    };

    $scope.listUpcomingEvents = function () {
        var date = new Date();
        var year = date.getFullYear();
        var month = date.getMonth();
        var day = date.getDate();
        gapi.client.calendar.events.list({
            'calendarId': 'primary',
            'timeMin': date.toISOString(),
            'timeMax': (new Date(year + 1, month, day + 1)).toISOString(),
            'showDeleted': false,
            'singleEvents': true,
            'maxResults': 11,
            'orderBy': 'startTime'
        }).then(function (response) {
            var events = response.result.items;
            $scope.checkUpcomingEvents(events);
        });
    };

    $scope.formatDateTime = function (dateTime) {
        var date = new Date(dateTime);
        var _date = " " + date.toLocaleDateString();
        var hours = date.getHours();
        var minutes = date.getMinutes();
        var ap = hours >= 12 ? "PM" : "AM";
        hours = hours % 12;
        hours = hours ? hours : 12;
        hours = hours < 10 ? "0" + hours : hours;
        minutes = minutes < 10 ? "0" + minutes : minutes;
        var _datetime = _date + " " + hours + ":" + minutes + " - " + ap;
        return _datetime;
    };

    $scope.checkSigninStatus = function (isSignedIn) {
        if (isSignedIn) {
            $scope.listUpcomingEvents();
        } else {
            gapi.auth2.getAuthInstance().signIn();
        }
    };

    $scope.UpdateModel = function () {
        $scope.calendarevent.DateBegin = $("#DateBegin").val();
        $scope.calendarevent.DateEnd = $("#DateEnd").val();
    };

    $scope.AddSchedule = function () {
        $scope.isAdding = true;
        $scope.isSignedIn = gapi.auth2.getAuthInstance().isSignedIn.get();
        $scope.hasHangout = false;
        $scope.calendarevent = {};
        $scope.CalendarId = "";
        $('#DateBegin').val('');
        $('#DateEnd').val('');
        $('#CalendarId').val(0);
        $('#Title').val('');
        $("#CalendarModal").modal();
    };
});
