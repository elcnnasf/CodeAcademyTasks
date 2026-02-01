function checkNumber(n) {
  if (n % 3 === 0 && n % 7 === 0) {
    return "3-ə və 7-ə bölünür";
  } else {
    return "3-ə və 7-ə bölünmür";
  }
}


function factorial(n) {
  let result = 1;

  for (let i = 1; i <= n; i++) {
    result *= i;
  }

  return result;
}


function sumOfEvenSquares(arr) {
  let sum = 0;

  for (let num of arr) {
    if (num % 2 === 0) {
      sum += num * num;
    }
  }

  return sum;
}


function login(mail, password) {
  if (mail === "emil@code.edu.az" && password === "12345") {
    console.log("Giriş olundu");
  } else {
    console.log("Mail və yaxud password səhvdir");
  }
}


function sumOfOdds(arr) {
  let sum = 0;

  for (let num of arr) {
    if (num % 2 !== 0) {
      sum += num;
    }
  }

  return sum;
}


function countEvens(arr) {
  let count = 0;

  for (let num of arr) {
    if (num % 2 === 0) {
      count++;
    }
  }

  return count;
}
