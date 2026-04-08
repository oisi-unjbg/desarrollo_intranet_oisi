
//CLIENT_ID = '325966847347-e3004hm3v1hfgel2mrq6psi4qpudlk39.apps.googleusercontent.com';
//API_KEY = 'AIzaSyA6FaRNRqpxEjhfW4DsvVh2gWs8xGRFy4Y';
//CLIENT_SECRET = 'thuolvmMQXLUJdm3tQYYdQYx';

_app.functions.googleKeys();

var DISCOVERY_DOCS = ["https://www.googleapis.com/discovery/v1/apis/calendar/v3/rest"];

var SCOPES =
    "https://www.googleapis.com/auth/calendar" + " " +
    "https://www.googleapis.com/auth/calendar.events" + " " +
    "https://www.googleapis.com/auth/calendar.readonly";


var authorizeButton = document.getElementById('authorize-button');

function handleClientLoad() {
    gapi.load('client:auth2', initClient);
}

function initClient() {
    gapi.client.init({
        apiKey: API_KEY,
        clientId: CLIENT_ID,
        clientSecret: CLIENT_SECRET,
        discoveryDocs: DISCOVERY_DOCS,
        scope: SCOPES
    }).then(function () {
        gapi.auth2.getAuthInstance().isSignedIn.listen(updateSigninStatus);
        updateSigninStatus(gapi.auth2.getAuthInstance().isSignedIn.get());
    });
}

function updateSigninStatus(isSignedIn) {
    if (isSignedIn) {
        if (window.location.pathname.includes("calendar")) {
            listUpcomingEvents();
        }
    }
    else {
    }
}

function handleSignoutClick(event) {
    gapi.auth2.getAuthInstance().signOut();
}

function addEvent(event) {
    var request = gapi.client.calendar.events.insert({
        'calendarId': 'primary',
        'resource': event,
        'conferenceDataVersion': 1,
        'sendNotifications': true
    });

    request.execute(function (event) {
        return event;
    });
};

function listUpcomingEvents() {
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
        showUnsyncEvents(events)
    });
}

function showUnsyncEvents(events) {
    if (angular.element(document.getElementById('CalendarView')).scope() != null) {
        angular.element(document.getElementById('CalendarView')).scope().showUnsyncEvents(events);
    }
}

function signOut() {
    var auth2 = gapi.auth2.getAuthInstance();
    auth2.signOut();
}