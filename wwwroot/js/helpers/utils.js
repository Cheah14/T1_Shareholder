import moment from 'moment';

export const timestampToTime = timestamp => {
  const now = new Date().getTime();
  const nowDate = moment.unix(now.toString().length === 13 ? now / 1000 : now).format('MM/DD');

  let date = moment.unix(timestamp.toString().length === 13 ? timestamp / 1000 : timestamp).format('MM/DD');
  if (date === 'Invalid date') {
    date = '';
  }

  return nowDate === date
    ? moment.unix(timestamp.toString().length === 13 ? timestamp / 1000 : timestamp).format('HH:mm')
    : date;
};

export const timestampToDateString = timestamp => {
    return moment.unix(timestamp.toString().length === 13 ? timestamp / 1000 : timestamp).format('LL');
};

export const timestampFromNow = timestamp => {
    return moment(timestamp).fromNow();
};

export const timestampToDateFormat = (timestamp, dateFormat) => {
    return moment.unix(timestamp.toString().length === 13 ? timestamp / 1000 : timestamp).format(dateFormat);
};

export const dateTimeToTimeStamp = (dateStr) => {
    return moment(dateStr).unix();
}

export const convertStringToDate = (dateString, dateFormat) => {
    return moment(dateString).format(dateFormat);
};

export const isUrl = urlString => {
    const regex = /^(http|https):\/\/[^ "]+$/;
    return regex.test(urlString);
};

export const isEmpty = value => {
    return value === null || value === undefined || value.length === 0;
};

export const isNull = value => {
    try {
        return value === null;
    } catch (e) {
        return false;
    }
};

export const getCookie = key => {
    let name = `${key}=`;
    let ca = document.cookie.split(';');
    for (let i = 0; i < ca.length; i++) {
        let c = ca[i];
        if (!c) continue;
        while (c.charAt(0) === ' ') {
            c = c.substring(1);
        }
        if (c.indexOf(name) === 0) {
            return c.substring(name.length, c.length);
        }
    }
    return '';
};

export const getVariableFromUrl = () => {
    let vars = {};
    let hashes = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
    for (let i = 0; i < hashes.length; i++) {
        let hash = hashes[i].split('=');
        vars[hash[0]] = hash[1];
    }
    return vars;
};

export const uuid4 = () => {
    let d = new Date().getTime();
    return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c) {
        const r = ((d + Math.random() * 16) % 16) | 0;
        d = Math.floor(d / 16);
        return (c === 'x' ? r : (r & 0x3) | 0x8).toString(16);
    });
};

export const protectFromXSS = text => {
    return typeof text === 'string'
        ? text
            .replace(/\&/g, '&amp;')
            .replace(/\</g, '&lt;')
            .replace(/\>/g, '&gt;')
            .replace(/\"/g, '&quot;')
            .replace(/\'/g, '&apos;')
        : text;
};

export const covertUnixTime = unixTime => {
    var date = new Date(unixTime * 1000);
    // Hours part from the timestamp
    var hours = date.getHours();
    // Minutes part from the timestamp
    var minutes = "0" + date.getMinutes();
    // Seconds part from the timestamp
    var seconds = "0" + date.getSeconds();

    // Will display time in 10:30:23 format
    var formattedTime = hours + ':' + minutes.substr(-2) + ':' + seconds.substr(-2);

    return formattedTime;
}

export const getCurrentDate = () => {
    let today = new Date();
    let day = today.getDate();
    let month = today.getMonth() + 1; // January is start from 0

    let year = today.getFullYear();
    
    if (day < 10) {
      day = '0' + day; 
    }
    if (month < 10) {
      month = '0' + month; 
    }

    today = `${day}-${month}-${year}`;

    return today;
}

export const isObjectEmpty = (object) => {
  for (var k in object)
  { 
    if (object.hasOwnProperty(k))
    { 
      return false;
    } 
  }
  return true; 
}